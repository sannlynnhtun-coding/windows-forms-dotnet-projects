namespace BakeryShop.Shared.Stock;

#region Shared stock operations

public sealed record StockMovement(
    string Id,
    string RequestHash,
    string Kind,
    long? ProductId,
    long? IngredientId,
    string Item,
    string Unit,
    long Delta,
    long BalanceAfter,
    string Note,
    string Operator,
    string Day,
    string RecordedUtc);

internal enum StockAction
{
    Production, Waste, IngredientUsed, IngredientReceived
}

#endregion

public sealed class BakeryStockLedger(BakeryShopDatabase database, BakerySession session, TimeProvider clock)
{
    internal Result<StockMovement> Record(
        Guid request,
        StockAction action,
        long itemId,
        long quantity,
        string note = "")
    {
        #region Validate and check for a replay of a stock movement

        if (!session.CanOperate)
            return Result<StockMovement>.Failure("SIGN_IN_REQUIRED", "Sign in to record stock.");

        if (request == Guid.Empty || itemId < 1 || quantity is < 1 or > BakeryLimits.MaximumMovement)
            return Result<StockMovement>.Failure(
                "INVALID_QUANTITY",
                "Choose an item and enter a positive whole quantity.");

        var id = request.ToString("N");
        var hash = new
        {
            action,
            itemId,
            quantity,
            note,
            session.Name
        }.Fingerprint();
        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var previous = connection.QuerySingleOrDefault<StockMovement>(
            "SELECT * FROM BakeryMovement WHERE Id=@id",
            new
            {
                id
            },
            transaction);

        if (previous is not null)
            return previous.RequestHash == hash
                ? Result<StockMovement>.Success(previous)
                : Result<StockMovement>.Failure(
                    "REPLAY_CHANGED",
                    "That movement request already has different details.");

        #endregion

        #region Load the relevant balance and check the new quantity

        var good = action is StockAction.Production or StockAction.Waste;
        var stock = good
            ? connection.QuerySingleOrDefault<Balance>(
                "SELECT Name,'unit' AS Unit,Stock FROM BakeryProduct WHERE Id=@itemId",
                new
                {
                    itemId
                },
                transaction)
            : connection.QuerySingleOrDefault<Balance>(
                "SELECT Name,Unit,Stock FROM BakeryIngredient WHERE Id=@itemId",
                new
                {
                    itemId
                },
                transaction);

        if (stock is null)
            return Result<StockMovement>.Failure("ITEM_MISSING", "The selected item is unavailable.");

        var delta = action is StockAction.Waste or StockAction.IngredientUsed ? -quantity : quantity;
        var balance = stock.Stock + delta;

        if (balance < 0)
            return Result<StockMovement>.Failure(
                "INSUFFICIENT_STOCK",
                $"Only {stock.Stock:N0} {stock.Unit} on hand for {stock.Name}.");

        if (balance > BakeryLimits.MaximumBalance)
            return Result<StockMovement>.Failure("STOCK_LIMIT", "The new balance exceeds the supported stock limit.");

        #endregion

        #region Save the balance and immutable movement together

        var updated = connection.Execute(
            good ? "UPDATE BakeryProduct SET Stock=@balance WHERE Id=@itemId AND Stock=@Stock"
                : "UPDATE BakeryIngredient SET Stock=@balance WHERE Id=@itemId AND Stock=@Stock",
            new
            {
                balance,
                itemId,
                stock.Stock
            },
            transaction);

        if (updated != 1)
            return Result<StockMovement>.Failure("STOCK_CHANGED", "The balance changed. Review stock and try again.");

        var now = clock.GetUtcNow();
        var kind = action switch
        {
            StockAction.Production => "Production",
            StockAction.Waste => "Waste",
            StockAction.IngredientUsed => "Ingredient used",
            _ => "Ingredient received"
        };
        var movement = new StockMovement(
            id,
            hash,
            kind,
            good ? itemId : null,
            good ? null : itemId,
            stock.Name,
            stock.Unit,
            delta,
            balance,
            note,
            session.Name,
            BakeryBusinessDay.From(now).Day,
            BakeryBusinessDay.Timestamp(
                now));

        connection.Execute(
            """
            INSERT INTO BakeryMovement VALUES(@Id,@RequestHash,@Kind,@ProductId,@IngredientId,
                @Item,@Unit,@Delta,@BalanceAfter,@Note,@Operator,@Day,@RecordedUtc)
            """,
            movement,
            transaction);

        transaction.Commit();

        return Result<StockMovement>.Success(movement);

        #endregion
    }

    private sealed record Balance(string Name, string Unit, long Stock);
}
