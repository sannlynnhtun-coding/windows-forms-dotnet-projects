using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public sealed class CatalogMaintenanceSavePracticeProductService(OperationLedger ledger, CatalogCapability catalog)
{
    public Result<SavePracticeProductResponse> SavePracticeProduct(
        SavePracticeProductRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the SavePracticeProduct action

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(SavePracticeProduct),
            request,
            (
            connection,
            transaction) =>
        {
            var result = catalog.Save(
                connection,
                transaction,
                new(
                request.ScopeId,
                request.ProductId,
                request.ExpectedRevision,
                request.Sku,
                request.Name,
                request.Unit,
                request.Price,
                request.Category,
                request.Active));

            return result.IsSuccess
                ? Result<SavePracticeProductResponse>.Success(new(result.Data.Id, result.Data.Revision), result.Message)
                : Result<SavePracticeProductResponse>.FromError(result);
        },
            cancellationToken);

        #endregion
    }
}
