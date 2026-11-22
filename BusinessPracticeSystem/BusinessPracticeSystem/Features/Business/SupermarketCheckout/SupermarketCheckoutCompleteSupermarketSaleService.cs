using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutCompleteSupermarketSaleService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog,
    StockCapability stock)
{
    public Result<CompleteSupermarketSaleResponse> CompleteSupermarketSale(
        CompleteSupermarketSaleRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the CompleteSupermarketSale action

        if (request.ScopeId != database.Context.Scope(1))
            return Result<CompleteSupermarketSaleResponse>.InvalidDataError("Select the supermarket practice scope.");

        if (request.Lines is null || request.Lines.Count is < 1 or > 100)
            return Result<CompleteSupermarketSaleResponse>.ValidationError("Add between one and 100 cart lines.");

        if (request.TaxRate < 0 || request.TaxRate > 100 || request.Tender < 0
            || decimal.Round(request.Tender, 2) != request.Tender)
            return Result<CompleteSupermarketSaleResponse>.ValidationError(
                "Use tax 0-100% and nonnegative tender with at most two decimal places.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(CompleteSupermarketSale),
            request,
            (
            connection,
            transaction) =>
        {
            var lines = new List<SupermarketReceiptLine>();
            var scaledLines = new List<(string ProductId, long Quantity, long Price)>();
            long subtotal = 0;

            foreach (var item in request.Lines)
            {
                var product = catalog.Product(connection, transaction, request.ScopeId, item.ProductId);

                if (product is null || !product.Active)
                    return Result<CompleteSupermarketSaleResponse>.NotFoundError(
                        "A cart product is unavailable. Refresh the catalog.");

                if (product.Revision != item.PriceRevision)
                    return Result<CompleteSupermarketSaleResponse>.InvalidDataError(
                        "A cart price changed. Refresh and confirm the new price before starting a new payment.");

                var quantity = item.Quantity.QuantityScaled(product.Unit is not ("kg" or "g" or "litre" or "m"));

                if (quantity.IsError)
                    return Result<CompleteSupermarketSaleResponse>.FromError(quantity);

                var amount = quantity.Data.Value.LineMinor(product.UnitPriceScaled);

                if (amount.IsError)
                    return Result<CompleteSupermarketSaleResponse>.FromError(amount);

                subtotal = checked(subtotal + amount.Data.Value);

                lines.Add(
                    new(
                    lines.Count + 1,
                    product.ProductId,
                    product.Name,
                    product.Unit,
                    item.Quantity,
                    product.UnitPriceScaled / 10000m,
                    amount.Data.Value / 100m));

                scaledLines.Add((product.ProductId, quantity.Data.Value, product.UnitPriceScaled));
            }

            var tax = (subtotal / 100m * (request.TaxRate / 100m)).MoneyMinor();
            var tender = request.Tender.MoneyMinor();

            if (tax.IsError)
                return Result<CompleteSupermarketSaleResponse>.FromError(tax);

            if (tender.IsError)
                return Result<CompleteSupermarketSaleResponse>.FromError(tender);

            var total = checked(subtotal + tax.Data.Value);

            if (tender.Data.Value < total)
                return Result<CompleteSupermarketSaleResponse>.ValidationError("Tender is less than the amount due.");

            using var currencyQuery = connection.Command(
                transaction,
                "SELECT Currency FROM Scope WHERE ScopeId=@s",
                ("@s", request.ScopeId));
            var currency = currencyQuery.ExecuteScalar() as string;

            if (currency is null)
                return Result<CompleteSupermarketSaleResponse>.NotFoundError("Practice scope not found.");

            var saleId = Guid.NewGuid().ToString();

            connection.Apply(
                transaction,
                "INSERT INTO Sale(ScopeId,SaleId,OperationId,BusinessDate,BranchId,Currency,GrossMinor,TaxMinor,TotalMinor,TenderMinor,ChangeMinor) VALUES(@s,@id,@op,@date,'',@currency,@subtotal,@tax,@total,@tender,@change)",
                ("@s", request.ScopeId),
                ("@id", saleId),
                ("@op", request.OperationId),
                ("@date", request.BusinessDate.ToString(
                    "yyyy-MM-dd")),
                ("@currency", currency),
                ("@subtotal", subtotal),
                ("@tax", tax.Data.Value),
                ("@total", total),
                ("@tender", tender.Data.Value),
                ("@change", tender.Data.Value - total));

            database.Checkpoint?.Invoke("AfterSaleHeader");

            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var scaled = scaledLines[index];
                var changed = stock.Adjust(
                    connection,
                    transaction,
                    new(request.ScopeId, scaled.ProductId),
                    -scaled.Quantity,
                    "Sell",
                    request.OperationId);

                if (changed.IsError)
                    return Result<CompleteSupermarketSaleResponse>.FromError(changed);

                connection.Apply(
                    transaction,
                    "INSERT INTO SaleLine(ScopeId,SaleId,LineNumber,ProductId,Name,Unit,QuantityScaled,UnitPriceScaled,LineTotalMinor) VALUES(@s,@id,@line,@p,@name,@unit,@q,@price,@total)",
                    ("@s", request.ScopeId),
                    ("@id", saleId),
                    ("@line", line.Number),
                    ("@p", line.ProductId),
                    ("@name", line.Name),
                    ("@unit", line.Unit),
                    ("@q", scaled.Quantity),
                    ("@price", scaled.Price),
                    ("@total", checked((long)(line.Total * 100))));
            }

            var receipt = new SupermarketReceipt(
                saleId,
                request.BusinessDate,
                currency,
                subtotal / 100m,
                tax.Data.Value / 100m,
                total / 100m,
                tender.Data.Value / 100m,
                (tender.Data.Value - total) / 100m,
                lines.AsReadOnly());

            return Result<CompleteSupermarketSaleResponse>.Success(new(receipt), "Sale recorded. Receipt saved.");
        },
            cancellationToken);

        #endregion
    }
}
