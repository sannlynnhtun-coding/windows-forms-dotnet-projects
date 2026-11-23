using BusinessPracticeSystem.Shared;
using Microsoft.Data.Sqlite;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

internal static class BookstoreRecords
{
    internal static bool Exists(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string scope,
        string productId)
    {
        #region Require metadata owned by the selected bookstore

        return connection.Number(
            transaction,
            "SELECT COUNT(*) FROM BookMetadata WHERE ScopeId=@s AND ProductId=@p",
            ("@s", scope),
            ("@p", productId)) == 1;

        #endregion
    }

    internal static IReadOnlyList<BookstoreBook> Read(
        SqliteConnection connection,
        string scope,
        string search,
        CancellationToken cancellationToken)
    {
        #region Read book metadata with its scoped catalog price and stock

        using var command = connection.Command(
            null,
            "SELECT p.ProductId,p.Sku,b.Title,b.Author,b.Isbn,b.Publisher,p.UnitPriceScaled,p.Revision,COALESCE((SELECT SUM(s.QuantityScaled) FROM StockBalance s WHERE s.ScopeId=p.ScopeId AND s.ProductId=p.ProductId),0),p.Active FROM Product p JOIN BookMetadata b ON b.ScopeId=p.ScopeId AND b.ProductId=p.ProductId WHERE p.ScopeId=@s AND (@search='' OR instr(lower(p.Sku||' '||b.Title||' '||b.Author||' '||COALESCE(b.Isbn,'')),lower(@search))>0) ORDER BY p.Sku",
            ("@s", scope),
            ("@search", search.Trim()));
        using var reader = command.ExecuteReader();
        var books = new List<BookstoreBook>();

        while (reader.Read())
        {
            cancellationToken.ThrowIfCancellationRequested();

            books.Add(
                new(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(
                4) ? null : reader.GetString(
                4),
                reader.IsDBNull(
                5) ? null : reader.GetString(
                5),
                reader.GetInt64(
                6) / 10000m,
                reader.GetInt64(
                7),
                reader.GetInt64(
                8) / 1000m,
                reader.GetBoolean(
                9)));
        }

        return books.AsReadOnly();

        #endregion
    }
}
