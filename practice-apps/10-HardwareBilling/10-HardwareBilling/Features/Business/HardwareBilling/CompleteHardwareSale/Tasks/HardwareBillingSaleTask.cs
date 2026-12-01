using HardwareBilling.Shared.Database;

namespace HardwareBilling.Features.Business.HardwareBilling;

public sealed class HardwareBillingSaleTask
{
    private readonly HardwareDatabase _database;

    public HardwareBillingSaleTask(HardwareDatabase database)
    {
        _database = database;
    }

    public Result<CompleteHardwareSaleResponse> ExecuteSale(CompleteHardwareSaleRequest request)
    {
        #region Validate bill lines and tender

        if (request.Lines.Count == 0)
            return Result<CompleteHardwareSaleResponse>.Failure("EMPTY_BILL", "Bill must contain at least one item.");

        if (request.TenderMinor <= 0)
            return Result<CompleteHardwareSaleResponse>.Failure("INVALID_TENDER", "Tender amount must be greater than zero.");

        foreach (var line in request.Lines)
        {
            if (line.ItemId.IsNullOrEmpty() || line.Quantity <= 0m)
                return Result<CompleteHardwareSaleResponse>.Failure("INVALID_LINE", "Each bill line requires a valid item and positive quantity.");
        }

        #endregion

        #region Commit hardware sale and decrement stock atomically

        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        var receiptLines = new List<HardwareReceiptLineDto>();
        var stockDeductions = new List<(string ItemId, long QtyScaled)>();
        long totalMinor = 0;

        foreach (var line in request.Lines)
        {
            using var selectCmd = connection.CreateCommand();
            selectCmd.Transaction = transaction;
            selectCmd.CommandText = "SELECT Name, Unit, IsWholeUnit, UnitPriceMinor, StockScaled FROM HardwareItem WHERE ItemId = $id;";
            AddParam(selectCmd, "$id", line.ItemId);

            using var reader = selectCmd.ExecuteReader();
            if (!reader.Read())
                return Result<CompleteHardwareSaleResponse>.Failure("ITEM_NOT_FOUND", $"Item '{line.ItemId}' was not found.");

            var name = reader.GetString(0);
            var unit = reader.GetString(1);
            var isWholeUnit = reader.GetInt64(2) == 1;
            var unitPriceMinor = reader.GetInt64(3);
            var stockScaled = reader.GetInt64(4);
            reader.Close();

            if (isWholeUnit && decimal.Truncate(line.Quantity) != line.Quantity)
                return Result<CompleteHardwareSaleResponse>.Failure("FRACTIONAL_WHOLE_UNIT", $"Item '{name}' ({unit}) requires a whole-unit quantity.");

            var qtyScaled = (long)decimal.Round(line.Quantity * 1000m, 0, MidpointRounding.AwayFromZero);
            if (stockScaled < qtyScaled)
                return Result<CompleteHardwareSaleResponse>.Failure("INSUFFICIENT_STOCK", $"Insufficient stock for '{name}'. Available: {stockScaled / 1000m} {unit}.");

            var lineTotalMinor = (long)decimal.Round(line.Quantity * unitPriceMinor, 0, MidpointRounding.AwayFromZero);
            totalMinor += lineTotalMinor;
            receiptLines.Add(new HardwareReceiptLineDto(line.ItemId, name, unit, unitPriceMinor, line.Quantity, lineTotalMinor));
            stockDeductions.Add((line.ItemId, qtyScaled));
        }

        if (request.TenderMinor < totalMinor)
            return Result<CompleteHardwareSaleResponse>.Failure("INSUFFICIENT_TENDER", $"Tender ({request.TenderMinor}) is less than total ({totalMinor}).");

        var changeMinor = request.TenderMinor - totalMinor;
        var saleId = "hw-sale-" + Guid.NewGuid().ToString("N")[..8];

        using (var saleCmd = connection.CreateCommand())
        {
            saleCmd.Transaction = transaction;
            saleCmd.CommandText = """
                INSERT INTO HardwareSale (SaleId, CreatedAtUtc, TotalMinor, TenderMinor, ChangeMinor)
                VALUES ($saleId, $createdAt, $total, $tender, $change);
                """;
            AddParam(saleCmd, "$saleId", saleId);
            AddParam(saleCmd, "$createdAt", DateTime.UtcNow.ToString("O"));
            AddParam(saleCmd, "$total", totalMinor);
            AddParam(saleCmd, "$tender", request.TenderMinor);
            AddParam(saleCmd, "$change", changeMinor);
            saleCmd.ExecuteNonQuery();
        }

        for (var i = 0; i < receiptLines.Count; i++)
        {
            var receiptLine = receiptLines[i];
            var deduction = stockDeductions[i];

            using (var lineCmd = connection.CreateCommand())
            {
                lineCmd.Transaction = transaction;
                lineCmd.CommandText = """
                    INSERT INTO HardwareSaleLine (SaleLineId, SaleId, ItemId, ItemName, Unit, UnitPriceMinor, QuantityScaled, LineTotalMinor)
                    VALUES ($lineId, $saleId, $itemId, $name, $unit, $unitPrice, $qtyScaled, $lineTotal);
                    """;
                AddParam(lineCmd, "$lineId", "hw-line-" + Guid.NewGuid().ToString("N")[..8]);
                AddParam(lineCmd, "$saleId", saleId);
                AddParam(lineCmd, "$itemId", receiptLine.ItemId);
                AddParam(lineCmd, "$name", receiptLine.ItemName);
                AddParam(lineCmd, "$unit", receiptLine.Unit);
                AddParam(lineCmd, "$unitPrice", receiptLine.UnitPriceMinor);
                AddParam(lineCmd, "$qtyScaled", deduction.QtyScaled);
                AddParam(lineCmd, "$lineTotal", receiptLine.LineTotalMinor);
                lineCmd.ExecuteNonQuery();
            }

            using (var stockCmd = connection.CreateCommand())
            {
                stockCmd.Transaction = transaction;
                stockCmd.CommandText = "UPDATE HardwareItem SET StockScaled = StockScaled - $qtyScaled WHERE ItemId = $itemId;";
                AddParam(stockCmd, "$qtyScaled", deduction.QtyScaled);
                AddParam(stockCmd, "$itemId", receiptLine.ItemId);
                stockCmd.ExecuteNonQuery();
            }
        }

        transaction.Commit();

        #endregion

        return Result<CompleteHardwareSaleResponse>.Success(
            new CompleteHardwareSaleResponse(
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
