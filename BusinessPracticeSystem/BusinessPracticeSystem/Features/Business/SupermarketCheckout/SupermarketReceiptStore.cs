using BusinessPracticeSystem.Shared.Stock;
using Microsoft.Data.Sqlite;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

internal static class SupermarketReceiptStore
{
    internal static SupermarketReceipt Present(SaleReceipt receipt)
    {
        #region Map capability output into the existing supermarket contract

        return new(
            receipt.SaleId,
            receipt.BusinessDate,
            receipt.Currency,
            receipt.Subtotal,
            receipt.Tax,
            receipt.Total,
            receipt.Tender,
            receipt.Change,
            receipt
                .Lines
                .Select(
                line => new SupermarketReceiptLine(
                line.Number,
                line.ProductId,
                line.Name,
                line.Unit,
                line.Quantity,
                line.UnitPrice,
                line.Total))
                .ToArray());

        #endregion
    }

    internal static IReadOnlyList<SupermarketReceipt> Recent(
        SqliteConnection connection,
        string scope,
        SalePosting posting)
    {
        #region Preserve the supermarket history boundary and original contract

        return posting.Recent(connection, scope).Take(20).Select(Present).ToArray();

        #endregion
    }
}
