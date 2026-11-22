using Microsoft.Data.Sqlite;
using BusinessPracticeSystem.Shared.Catalog;
using Shared;

namespace BusinessPracticeSystem.Shared.Stock;

public sealed class SalePosting(CatalogCapability catalog, StockCapability stock)
{
    public Result<SaleReceipt> Post(
        SqliteConnection connection,
        SqliteTransaction transaction,
        PostingRequest request,
        Action<string>? checkpoint = null)
    {
        #region Validate shared precision and immutable line inputs

        if (request.Lines.Count is < 1 or > 100 || request.TaxRate < 0 || request.TaxRate > 100 || request.Tender < 0
            || decimal.Round(
            request.Tender,
            2) != request.Tender)
            return Result<SaleReceipt>.ValidationError(
                "Add 1-100 lines, tax 0-100%, and valid cash tender with at most two decimal places.");

        var lines = new List<SaleReceiptLine>();
        var scaled = new List<(PostingLine Input, long Quantity, long Price)>();
        long subtotal = 0;

        foreach (var item in request.Lines)
        {
            if (item.Stock.ScopeId != request.ScopeId || item.Stock.BranchId != request.BranchId
                || item.ChargesMinor < 0)
                return Result<SaleReceipt>.InvalidDataError(
                    "Cart lines must belong to the selected title and branch, with nonnegative charges.");

            var product = catalog.Product(connection, transaction, request.ScopeId, item.Stock.ProductId);

            if (product is null || !product.Active)
                return Result<SaleReceipt>.NotFoundError("A cart product is unavailable. Refresh the catalog.");

            if (product.Revision != item.PriceRevision)
                return Result<SaleReceipt>.InvalidDataError(
                    "A cart price changed. Refresh and confirm the new price before starting a new payment.");

            var quantity = item.Quantity.QuantityScaled(item.WholeUnits);

            if (quantity.IsError)
                return Result<SaleReceipt>.FromError(quantity);

            var price = (item.OverridePrice ?? product.UnitPriceScaled / 10000m).PriceScaled();

            if (price.IsError)
                return Result<SaleReceipt>.FromError(price);

            var amount = quantity.Data.Value.LineMinor(price.Data.Value);

            if (amount.IsError)
                return Result<SaleReceipt>.FromError(amount);

            var lineMinor = checked(amount.Data.Value + item.ChargesMinor);

            subtotal = checked(subtotal + lineMinor);

            lines.Add(
                new(
                lines.Count + 1,
                product.ProductId,
                product.Name,
                product.Unit,
                item.Quantity,
                price.Data.Value / 10000m,
                lineMinor / 100m,
                item.Stock.VariantKey,
                item.Stock.BatchKey,
                item.SerialValue,
                item.Stock.BinKey,
                item.ChargesMinor / 100m));

            scaled.Add((item, quantity.Data.Value, price.Data.Value));
        }

        #endregion

        #region Calculate receipt totals from captured prices

        var tax = (subtotal / 100m * (request.TaxRate / 100m)).MoneyMinor();
        var tender = request.Tender.MoneyMinor();

        if (tax.IsError)
            return Result<SaleReceipt>.FromError(tax);

        if (tender.IsError)
            return Result<SaleReceipt>.FromError(tender);

        var total = checked(subtotal + tax.Data.Value);

        if (tender.Data.Value < total)
            return Result<SaleReceipt>.ValidationError("Tender is less than the amount due.");

        using var currencyQuery = connection.Command(
            transaction,
            "SELECT Currency FROM Scope WHERE ScopeId=@s",
            ("@s", request.ScopeId));
        var currency = currencyQuery.ExecuteScalar() as string;

        if (currency is null)
            return Result<SaleReceipt>.NotFoundError("Practice scope not found.");

        #endregion

        #region Post header, immutable lines and stock in the caller transaction

        var saleId = Guid.NewGuid().ToString();

        connection.Apply(
            transaction,
            "INSERT INTO Sale(ScopeId,SaleId,OperationId,BusinessDate,BranchId,Currency,GrossMinor,TaxMinor,TotalMinor,TenderMinor,ChangeMinor) VALUES(@s,@id,@op,@date,@branch,@currency,@subtotal,@tax,@total,@tender,@change)",
            ("@s", request.ScopeId),
            ("@id", saleId),
            ("@op", request.OperationId),
            ("@date", request.BusinessDate.ToString(
                "yyyy-MM-dd")),
            ("@branch", request.BranchId),
            ("@currency", currency),
            ("@subtotal", subtotal),
            ("@tax", tax.Data.Value),
            ("@total", total),
            ("@tender", tender.Data.Value),
            ("@change", tender.Data.Value - total));

        checkpoint?.Invoke("AfterSaleHeader");

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var input = scaled[index];
            var changed = stock.Adjust(
                connection,
                transaction,
                input.Input.Stock,
                -input.Quantity,
                "Sell",
                request.OperationId);

            if (changed.IsError)
                return Result<SaleReceipt>.FromError(changed);

            connection.Apply(
                transaction,
                "INSERT INTO SaleLine(ScopeId,SaleId,LineNumber,ProductId,Name,Unit,QuantityScaled,UnitPriceScaled,VariantKey,BatchKey,SerialValue,BinKey,ChargesMinor,LineTotalMinor) VALUES(@s,@id,@line,@p,@name,@unit,@q,@price,@variant,@batch,@serial,@bin,@charges,@total)",
                ("@s", request.ScopeId),
                ("@id", saleId),
                ("@line", line.Number),
                ("@p", line.ProductId),
                ("@name", line.Name),
                ("@unit", line.Unit),
                ("@q", input.Quantity),
                ("@price", input.Price),
                ("@variant", line.VariantKey),
                ("@batch", line.BatchKey),
                ("@serial", line.SerialValue),
                ("@bin", line.BinKey),
                ("@charges", input.Input.ChargesMinor),
                ("@total", checked((long)(line.Total * 100))));
        }

        return Result<SaleReceipt>.Success(
            new(
            saleId,
            request.BusinessDate,
            currency,
            subtotal / 100m,
            tax.Data.Value / 100m,
            total / 100m,
            tender.Data.Value / 100m,
            (tender.Data.Value - total) / 100m,
            lines.AsReadOnly()),
            "Sale recorded. Receipt saved.");

        #endregion
    }

    public IReadOnlyList<SaleReceipt> Recent(SqliteConnection connection, string scope, DateOnly? date = null)
    {
        #region Read immutable receipt snapshots without current-price joins

        var receipts = new List<SaleReceipt>();

        using (var command = connection.Command(
            null,
            "SELECT SaleId,BusinessDate,Currency,GrossMinor,TaxMinor,TotalMinor,TenderMinor,ChangeMinor FROM Sale WHERE ScopeId=@s AND (@date='' OR BusinessDate=@date) ORDER BY rowid DESC LIMIT 100",
            ("@s", scope),
            ("@date", date?.ToString("yyyy-MM-dd") ?? "")))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                receipts.Add(
                    new(
                    reader.GetString(0),
                    DateOnly.ParseExact(reader.GetString(1), "yyyy-MM-dd"),
                    reader.GetString(
                    2),
                    reader.GetInt64(3) / 100m,
                    reader.GetInt64(4) / 100m,
                    reader.GetInt64(5) / 100m,
                    reader.GetInt64(6) / 100m,
                    reader.GetInt64(7) / 100m,
                    Array.Empty<SaleReceiptLine>()));
        }

        for (var index = 0; index < receipts.Count; index++)
        {
            using var command = connection.Command(
                null,
                "SELECT LineNumber,ProductId,Name,Unit,QuantityScaled,UnitPriceScaled,LineTotalMinor,VariantKey,BatchKey,SerialValue,BinKey,ChargesMinor FROM SaleLine WHERE ScopeId=@s AND SaleId=@id ORDER BY LineNumber",
                ("@s", scope),
                ("@id", receipts[index].SaleId));
            using var reader = command.ExecuteReader();
            var lines = new List<SaleReceiptLine>();

            while (reader.Read())
                lines.Add(
                    new(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetInt64(
                    4) / 1000m,
                    reader.GetInt64(5) / 10000m,
                    reader.GetInt64(6) / 100m,
                    reader.GetString(7),
                    reader.GetString(8),
                    reader.GetString(
                        9),
                    reader.GetString(
                        10),
                    reader.GetInt64(
                        11) / 100m));

            receipts[index] = receipts[index] with
            {
                Lines = lines.AsReadOnly()
            };
        }

        return receipts.AsReadOnly();

        #endregion
    }

    public SaleDaySummary Summary(SqliteConnection connection, string scope, DateOnly date)
    {
        #region Summarize only committed receipt totals for the business date

        using var command = connection.Command(
            null,
            "SELECT SaleId,TotalMinor FROM Sale WHERE ScopeId=@s AND BusinessDate=@date ORDER BY rowid",
            ("@s", scope),
            ("@date", date.ToString(
            "yyyy-MM-dd")));
        using var reader = command.ExecuteReader();
        var references = new List<string>();
        long total = 0;

        while (reader.Read())
        {
            references.Add(reader.GetString(0));

            total = checked(total + reader.GetInt64(1));
        }

        return new(references.Count, total / 100m, references.AsReadOnly());

        #endregion
    }
}
