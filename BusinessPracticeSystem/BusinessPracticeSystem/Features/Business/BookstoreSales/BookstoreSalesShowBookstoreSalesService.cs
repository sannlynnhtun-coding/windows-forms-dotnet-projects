using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed class BookstoreSalesShowBookstoreSalesService(PracticeDatabase database)
{
    public Result<ShowBookstoreSalesResponse> ShowBookstoreSales(
        ShowBookstoreSalesRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowBookstoreSales action

        if (request.ScopeId != database.Context.Scope(12))
            return Result<ShowBookstoreSalesResponse>.InvalidDataError("Select the bookstore practice title.");

        return database.Read(
            connection => Result<ShowBookstoreSalesResponse>.Success(
            new(BookstoreRecords.Read(connection, request.ScopeId, request.Search ?? "", cancellationToken)),
            "Book catalog loaded."),
            cancellationToken);

        #endregion
    }
}
