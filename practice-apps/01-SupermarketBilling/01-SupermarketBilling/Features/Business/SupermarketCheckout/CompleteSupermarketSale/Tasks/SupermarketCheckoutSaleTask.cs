using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutSaleTask
{
    private readonly SupermarketDatabase _database;

    public SupermarketCheckoutSaleTask(SupermarketDatabase database)
    {
        _database = database;
    }

    public Result<CompleteSupermarketSaleResponse> ExecuteSale(CompleteSupermarketSaleRequest request)
    {
        #region Validate cart lines and tender

        if (request.Lines.Count == 0)
            return Result<CompleteSupermarketSaleResponse>.Failure("EMPTY_CART", "Cart must contain at least one item.");

        if (request.TenderMinor <= 0)
            return Result<CompleteSupermarketSaleResponse>.Failure("INVALID_TENDER", "Tender amount must be greater than zero.");

        foreach (var line in request.Lines)
        {
            if (line.ProductId.IsNullOrEmpty() || line.Quantity <= 0)
                return Result<CompleteSupermarketSaleResponse>.Failure("INVALID_LINE", "Each cart line requires a valid product and positive quantity.");
        }

        #endregion

        #region Commit sale and decrement stock atomically

        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        var receiptLines = new List<ReceiptLineDto>();
        long totalMinor = 0;

        foreach (var line in request.Lines)
        {
            using var selectCmd = connection.CreateCommand();
            selectCmd.Transaction = transaction;
            selectCmd.CommandText = "SELECT Name, UnitPriceMinor, StockQty FROM Product WHERE ProductId = $id;";
            var pId = selectCmd.CreateParameter();
            pId.ParameterName = "$id";
            pId.Value = line.ProductId;
            selectCmd.Parameters.Add(pId);

            using var reader = selectCmd.ExecuteReader();
            if (!reader.Read())
                return Result<CompleteSupermarketSaleResponse>.Failure("PRODUCT_NOT_FOUND", $"Product '{line.ProductId}' was not found.");

            var name = reader.GetString(0);
            var unitPriceMinor = reader.GetInt64(1);
            var stockQty = reader.GetInt32(2);
            reader.Close();

            if (stockQty < line.Quantity)
                return Result<CompleteSupermarketSaleResponse>.Failure("INSUFFICIENT_STOCK", $"Insufficient stock for '{name}'. Available: {stockQty}.");

            var lineTotalMinor = unitPriceMinor * line.Quantity;
            totalMinor += lineTotalMinor;
            receiptLines.Add(new ReceiptLineDto(line.ProductId, name, unitPriceMinor, line.Quantity, lineTotalMinor));
        }

        if (request.TenderMinor < totalMinor)
            return Result<CompleteSupermarketSaleResponse>.Failure("INSUFFICIENT_TENDER", $"Tender ({request.TenderMinor}) is less than total ({totalMinor}).");

        var changeMinor = request.TenderMinor - totalMinor;
        var saleId = "sale-" + Guid.NewGuid().ToString("N")[..8];

        using (var saleCmd = connection.CreateCommand())
        {
            saleCmd.Transaction = transaction;
            saleCmd.CommandText = """
                INSERT INTO Sale (SaleId, CreatedAtUtc, TotalMinor, TenderMinor, ChangeMinor)
                VALUES ($saleId, $createdAt, $total, $tender, $change);
                """;
            AddParam(saleCmd, "$saleId", saleId);
            AddParam(saleCmd, "$createdAt", DateTime.UtcNow.ToString("O"));
            AddParam(saleCmd, "$total", totalMinor);
            AddParam(saleCmd, "$tender", request.TenderMinor);
            AddParam(saleCmd, "$change", changeMinor);
            saleCmd.ExecuteNonQuery();
        }

        foreach (var receiptLine in receiptLines)
        {
            using (var lineCmd = connection.CreateCommand())
            {
                lineCmd.Transaction = transaction;
                lineCmd.CommandText = """
                    INSERT INTO SaleLine (SaleLineId, SaleId, ProductId, ProductName, UnitPriceMinor, Quantity, LineTotalMinor)
                    VALUES ($lineId, $saleId, $productId, $name, $unitPrice, $qty, $lineTotal);
                    """;
                AddParam(lineCmd, "$lineId", "line-" + Guid.NewGuid().ToString("N")[..8]);
                AddParam(lineCmd, "$saleId", saleId);
                AddParam(lineCmd, "$productId", receiptLine.ProductId);
                AddParam(lineCmd, "$name", receiptLine.ProductName);
                AddParam(lineCmd, "$unitPrice", receiptLine.UnitPriceMinor);
                AddParam(lineCmd, "$qty", receiptLine.Quantity);
                AddParam(lineCmd, "$lineTotal", receiptLine.LineTotalMinor);
                lineCmd.ExecuteNonQuery();
            }

            using (var stockCmd = connection.CreateCommand())
            {
                stockCmd.Transaction = transaction;
                stockCmd.CommandText = "UPDATE Product SET StockQty = StockQty - $qty WHERE ProductId = $productId;";
                AddParam(stockCmd, "$qty", receiptLine.Quantity);
                AddParam(stockCmd, "$productId", receiptLine.ProductId);
                stockCmd.ExecuteNonQuery();
            }
        }

        transaction.Commit();

        #endregion

        return Result<CompleteSupermarketSaleResponse>.Success(
            new CompleteSupermarketSaleResponse(
                saleId,
                totalMinor,
                request.TenderMinor,
                changeMinor,
                receiptLines));
    }

    private static void AddParam(IDbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}
