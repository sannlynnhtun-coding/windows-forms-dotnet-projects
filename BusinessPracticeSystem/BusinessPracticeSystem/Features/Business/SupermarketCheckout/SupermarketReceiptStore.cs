using Microsoft.Data.Sqlite;
using Shared;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

internal static class SupermarketReceiptStore
{
    internal static IReadOnlyList<SupermarketReceipt> Recent(SqliteConnection connection, string scope)
    {
        #region Read persisted receipt headers without current-price joins

        var receipts = new List<SupermarketReceipt>();

        using (var command = connection.Command(
            null,
            "SELECT SaleId,BusinessDate,Currency,GrossMinor,TaxMinor,TotalMinor,TenderMinor,ChangeMinor FROM Sale WHERE ScopeId=@s ORDER BY rowid DESC LIMIT 20",
            ("@s", scope)))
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
                    Array.Empty<SupermarketReceiptLine>()));
        }

        for (var index = 0; index < receipts.Count; index++)
        {
            var receipt = receipts[index];
            using var command = connection.Command(
                null,
                "SELECT LineNumber,ProductId,Name,Unit,QuantityScaled,UnitPriceScaled,LineTotalMinor FROM SaleLine WHERE ScopeId=@s AND SaleId=@id ORDER BY LineNumber",
                ("@s", scope),
                ("@id", receipt.SaleId));
            using var reader = command.ExecuteReader();
            var lines = new List<SupermarketReceiptLine>();

            while (reader.Read())
                lines.Add(
                    new(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetInt64(4) / 1000m,
                    reader.GetInt64(5) / 10000m,
                    reader.GetInt64(6) / 100m));

            receipts[index] = receipt with
            {
                Lines = lines.AsReadOnly()
            };
        }

        return receipts.AsReadOnly();

        #endregion
    }
}
