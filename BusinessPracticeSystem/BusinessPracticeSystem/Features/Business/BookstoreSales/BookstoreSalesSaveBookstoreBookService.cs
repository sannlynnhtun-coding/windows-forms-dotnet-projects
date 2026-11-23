using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed class BookstoreSalesSaveBookstoreBookService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog)
{
    public Result<SaveBookstoreBookResponse> SaveBookstoreBook(
        SaveBookstoreBookRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the SaveBookstoreBook action

        if (request.ScopeId != database.Context.Scope(12))
            return Result<SaveBookstoreBookResponse>.InvalidDataError("Select the bookstore practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(SaveBookstoreBook),
            request,
            (
            connection,
            transaction) =>
        {
            if (request.Title.IsNullOrEmpty() || request.Author.IsNullOrEmpty())
                return Result<SaveBookstoreBookResponse>.ValidationError("Book title and author are required.");

            var saved = catalog.Save(
                connection,
                transaction,
                new(
                request.ScopeId,
                request.ProductId,
                request.ExpectedRevision,
                request.Sku,
                request.Title,
                "copy",
                request.Price,
                "Books",
                request.Active));

            if (saved.IsError)
                return Result<SaveBookstoreBookResponse>.FromError(saved);

            database.Checkpoint?.Invoke("AfterBookProduct");

            connection.Apply(
                transaction,
                "INSERT INTO BookMetadata(ScopeId,ProductId,Isbn,Title,Author,Publisher) VALUES(@s,@p,@isbn,@title,@author,@publisher) ON CONFLICT(ScopeId,ProductId) DO UPDATE SET Isbn=excluded.Isbn,Title=excluded.Title,Author=excluded.Author,Publisher=excluded.Publisher",
                ("@s", request.ScopeId),
                ("@p", saved.Data.Id),
                ("@isbn", request.Isbn.IsNullOrEmpty() ? null : request.Isbn.Trim()),
                ("@title", request.Title.Trim()),
                ("@author", request.Author.Trim()),
                ("@publisher", request.Publisher.IsNullOrEmpty() ? null : request.Publisher.Trim()));

            return Result<SaveBookstoreBookResponse>.Success(new(saved.Data.Id, saved.Data.Revision), "Book saved.");
        },
            cancellationToken);

        #endregion
    }
}
