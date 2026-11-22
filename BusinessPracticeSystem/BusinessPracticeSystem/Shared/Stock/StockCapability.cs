using Microsoft.Data.Sqlite;
using Shared;

namespace BusinessPracticeSystem.Shared.Stock;

public sealed class StockCapability
{
    #region Scoped stock queries

    public long Balance(SqliteConnection connection, SqliteTransaction? transaction, StockKey key) => connection.Number(
        transaction,
        "SELECT QuantityScaled FROM StockBalance WHERE ScopeId=@s AND ProductId=@p AND VariantKey=@v AND BatchKey=@b AND BinKey=@bin AND BranchId=@branch",
        Values(
            key));

    public long Available(SqliteConnection connection, SqliteTransaction? transaction, StockKey key) =>
        Balance(connection, transaction, key) - connection.Number(
            transaction,
            "SELECT COALESCE(SUM(QuantityScaled),0) FROM Reservation WHERE ScopeId=@s AND ProductId=@p AND VariantKey=@v AND BatchKey=@b AND BinKey=@bin AND BranchId=@branch AND State='Active'",
            Values(
                key));

    private static (string, object?)[] Values(StockKey key) => new (string, object?)[]
    {
        ("@s", key.ScopeId), ("@p", key.ProductId), ("@v", key.VariantKey),
        ("@b", key.BatchKey), ("@bin", key.BinKey), ("@branch", key.BranchId)
    };

    #endregion

    public Result<StockOutcome> Adjust(
        SqliteConnection connection,
        SqliteTransaction transaction,
        StockKey key,
        long delta,
        string kind,
        string operationId)
    {
        #region Validate identities, dimensions and available quantity

        if (delta == 0)
            return Result<StockOutcome>.ValidationError("Stock movement quantity cannot be zero.");

        if (connection.Number(
            transaction,
            "SELECT COUNT(*) FROM Product WHERE ScopeId=@s AND ProductId=@p AND Active=1",
            ("@s", key.ScopeId),
            ("@p", key.ProductId)) != 1)
            return Result<StockOutcome>.NotFoundError("Active product not found in this title.");

        if (!key.VariantKey.IsNullOrEmpty()
            && connection.Number(
            transaction,
            "SELECT COUNT(*) FROM Variant WHERE ScopeId=@s AND ProductId=@p AND VariantId=@v",
            ("@s", key.ScopeId),
            ("@p", key.ProductId),
            ("@v", key.VariantKey)) != 1)
            return Result<StockOutcome>.NotFoundError("Product variant not found.");

        if (!key.BatchKey.IsNullOrEmpty()
            && connection.Number(
            transaction,
            "SELECT COUNT(*) FROM Batch WHERE ScopeId=@s AND ProductId=@p AND BatchId=@b",
            ("@s", key.ScopeId),
            ("@p", key.ProductId),
            ("@b", key.BatchKey)) != 1)
            return Result<StockOutcome>.NotFoundError("Product batch not found.");

        if (!key.BinKey.IsNullOrEmpty()
            && connection.Number(
            transaction,
            "SELECT COUNT(*) FROM Bin WHERE ScopeId=@s AND BinId=@bin",
            ("@s", key.ScopeId),
            ("@bin", key.BinKey)) != 1)
            return Result<StockOutcome>.NotFoundError("Warehouse bin not found.");

        if (delta < 0 && (decimal)Available(connection, transaction, key) + delta < 0)
            return Result<StockOutcome>.ValidationError("Insufficient available stock.");

        long updated;

        try
        {
            updated = checked(Balance(connection, transaction, key) + delta);
        }
        catch (OverflowException)
        {
            return Result<StockOutcome>.ValidationError("Stock quantity exceeds supported limits.");
        }

        #endregion

        #region Persist the balance and its movement in the caller transaction

        var values = Values(key).Concat(new (string, object?)[] { ("@q", updated) }).ToArray();

        connection.Apply(
            transaction,
            "INSERT INTO StockBalance(ScopeId,ProductId,VariantKey,BatchKey,BinKey,BranchId,QuantityScaled) VALUES(@s,@p,@v,@b,@bin,@branch,@q) ON CONFLICT(ScopeId,ProductId,VariantKey,BatchKey,BinKey,BranchId) DO UPDATE SET QuantityScaled=excluded.QuantityScaled",
            values);

        connection.Apply(
            transaction,
            "INSERT INTO StockMovement(ScopeId,MovementId,OperationId,ProductId,VariantKey,BatchKey,BinKey,BranchId,QuantityScaled,MovementKind,RecordedAt) VALUES(@s,@id,@op,@p,@v,@b,@bin,@branch,@delta,@kind,@time)",
            Values(key)
                .Concat(
                new (string, object?)[]
            {
                ("@id", Guid.NewGuid().ToString()), ("@op", operationId), ("@delta", delta),
                ("@kind", kind), ("@time", DateTimeOffset.UtcNow.ToString("O"))
            })
                .ToArray());

        return Result<StockOutcome>.Success(new(updated));

        #endregion
    }

    public Result<StockOutcome> Transfer(
        SqliteConnection connection,
        SqliteTransaction transaction,
        StockKey sourceKey,
        string destinationBin,
        long quantity,
        string operationId,
        Action<string>? checkpoint = null)
    {
        #region Transfer both legs without an independent commit

        if (quantity <= 0 || sourceKey.BinKey == destinationBin || destinationBin.IsNullOrEmpty())
            return Result<StockOutcome>.ValidationError("Choose different bins and a positive transfer quantity.");

        var issued = Adjust(connection, transaction, sourceKey, -quantity, "Transfer", operationId);

        if (issued.IsError)
            return issued;

        checkpoint?.Invoke("BetweenTransferLegs");

        return Adjust(
            connection,
            transaction,
            sourceKey with
            {
                BinKey = destinationBin
            },
            quantity,
            "Transfer",
            operationId);

        #endregion
    }

    public Result<ReservationOutcome> Reserve(
        SqliteConnection connection,
        SqliteTransaction transaction,
        StockKey key,
        ReservationOwner owner,
        long quantity)
    {
        #region Reserve only available stock for one fulfillment owner

        if (quantity <= 0 || Available(connection, transaction, key) < quantity)
            return Result<ReservationOutcome>.ValidationError("Insufficient available stock to pick this order.");

        connection.Apply(
            transaction,
            "INSERT INTO Reservation(ScopeId,ReservationId,ExternalStore,ExternalOrderId,ProductId,VariantKey,BatchKey,BinKey,BranchId,QuantityScaled,State) VALUES(@s,@id,@store,@order,@p,@v,@b,@bin,@branch,@q,'Active')",
            Values(key)
                .Concat(
                new (string, object?)[]
            {
                ("@id", Guid.NewGuid().ToString()), ("@store", owner.StoreId), ("@order", owner.OrderId), ("@q", quantity)
            })
                .ToArray());

        return Result<ReservationOutcome>.Success(new(1));

        #endregion
    }

    public Result<ReservationOutcome> Consume(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string scope,
        ReservationOwner owner,
        string operationId)
    {
        #region Load and consume the exact active reservations atomically

        var reservations = new List<(StockKey Key, long Quantity)>();

        using (var command = connection.Command(
            transaction,
            "SELECT ProductId,VariantKey,BatchKey,BinKey,BranchId,QuantityScaled FROM Reservation WHERE ScopeId=@s AND ExternalStore=@store AND ExternalOrderId=@order AND State='Active'",
            ("@s", scope),
            ("@store", owner.StoreId),
            ("@order", owner.OrderId)))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                reservations.Add(
                    (new(
                    scope,
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(
                    3),
                    reader.GetString(
                    4)), reader.GetInt64(
                    5)));
        }

        if (reservations.Count == 0)
            return Result<ReservationOutcome>.InvalidDataError("No active pick reservation exists for this order.");

        connection.Apply(
            transaction,
            "UPDATE Reservation SET State='Consumed' WHERE ScopeId=@s AND ExternalStore=@store AND ExternalOrderId=@order AND State='Active'",
            ("@s", scope),
            ("@store", owner.StoreId),
            ("@order", owner.OrderId));

        foreach (var reservation in reservations)
        {
            var issued = Adjust(
                connection,
                transaction,
                reservation.Key,
                -reservation.Quantity,
                "Dispatch",
                operationId);

            if (issued.IsError)
                return Result<ReservationOutcome>.FromError(issued);
        }

        return Result<ReservationOutcome>.Success(new(reservations.Count));

        #endregion
    }
}
