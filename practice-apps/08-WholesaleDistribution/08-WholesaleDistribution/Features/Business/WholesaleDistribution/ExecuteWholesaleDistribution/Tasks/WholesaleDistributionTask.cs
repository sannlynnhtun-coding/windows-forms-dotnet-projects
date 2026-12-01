using WholesaleDistribution.Shared.Database;

namespace WholesaleDistribution.Features.Business.WholesaleDistribution;

public sealed class WholesaleDistributionTask
{
    private readonly WholesaleDistributionDatabase _database;

    public WholesaleDistributionTask(WholesaleDistributionDatabase database)
    {
        _database = database;
    }

    public Result<ExecuteWholesaleDistributionResponse> Execute(ExecuteWholesaleDistributionRequest request)
    {
        #region Validate input

        if (request.ItemId.IsNullOrEmpty() || request.Quantity <= 0)
            return Result<ExecuteWholesaleDistributionResponse>.Failure("INVALID_INPUT", "A valid item and positive quantity are required.");

        #endregion

        #region Commit operation atomically

        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        long unitPriceMinor;
        int availableQty;
        using (var selectCmd = connection.CreateCommand())
        {
            selectCmd.Transaction = transaction;
            selectCmd.CommandText = "SELECT UnitPriceMinor, Quantity FROM PracticeItem WHERE ItemId = $id;";
            var p = selectCmd.CreateParameter();
            p.ParameterName = "$id";
            p.Value = request.ItemId;
            selectCmd.Parameters.Add(p);

            using var reader = selectCmd.ExecuteReader();
            if (!reader.Read())
                return Result<ExecuteWholesaleDistributionResponse>.Failure("NOT_FOUND", $"Item '{request.ItemId}' was not found.");

            unitPriceMinor = reader.GetInt64(0);
            availableQty = reader.GetInt32(1);
        }

        if (availableQty < request.Quantity)
            return Result<ExecuteWholesaleDistributionResponse>.Failure("INSUFFICIENT_STOCK", $"Insufficient quantity. Available: {availableQty}.");

        var totalMinor = unitPriceMinor * request.Quantity;
        var opId = "op-" + Guid.NewGuid().ToString("N")[..8];

        using (var opCmd = connection.CreateCommand())
        {
            opCmd.Transaction = transaction;
            opCmd.CommandText = """
                INSERT INTO PracticeOperation (OperationId, ItemId, Quantity, TotalMinor, CreatedAtUtc)
                VALUES ($opId, $itemId, $qty, $total, $createdAt);
                """;
            AddParam(opCmd, "$opId", opId);
            AddParam(opCmd, "$itemId", request.ItemId);
            AddParam(opCmd, "$qty", request.Quantity);
            AddParam(opCmd, "$total", totalMinor);
            AddParam(opCmd, "$createdAt", DateTime.UtcNow.ToString("O"));
            opCmd.ExecuteNonQuery();
        }

        using (var updateCmd = connection.CreateCommand())
        {
            updateCmd.Transaction = transaction;
            updateCmd.CommandText = "UPDATE PracticeItem SET Quantity = Quantity - $qty WHERE ItemId = $itemId;";
            AddParam(updateCmd, "$qty", request.Quantity);
            AddParam(updateCmd, "$itemId", request.ItemId);
            updateCmd.ExecuteNonQuery();
        }

        transaction.Commit();

        #endregion

        return Result<ExecuteWholesaleDistributionResponse>.Success(
            new ExecuteWholesaleDistributionResponse(opId, request.ItemId, request.Quantity, totalMinor));
    }

    private static void AddParam(IDbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}
