using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed class BookstoreSalesGetBookstoreSalesService(PracticeDatabase database, SalePosting posting)
{
    public Result<GetBookstoreSalesResponse> GetBookstoreSales(
        GetBookstoreSalesRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the GetBookstoreSales action

        if (request.ScopeId != database.Context.Scope(12))
            return Result<GetBookstoreSalesResponse>.InvalidDataError("Select the bookstore practice title.");

        return database.Read(
            connection => Result<GetBookstoreSalesResponse>.Success(
            new(
            posting.Recent(
            connection,
            request.ScopeId,
            request.BusinessDate)),
            "Saved book sales loaded (latest 100 for the selected date)."),
            cancellationToken);

        #endregion
    }
}
