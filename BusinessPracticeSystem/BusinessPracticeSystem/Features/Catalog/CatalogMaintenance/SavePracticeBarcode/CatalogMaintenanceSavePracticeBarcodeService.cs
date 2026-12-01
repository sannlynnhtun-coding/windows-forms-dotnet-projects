using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public sealed class CatalogMaintenanceSavePracticeBarcodeService(OperationLedger ledger, CatalogCapability catalog)
{
    public Result<SavePracticeBarcodeResponse> SavePracticeBarcode(
        SavePracticeBarcodeRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the SavePracticeBarcode action

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(SavePracticeBarcode),
            request,
            (
            connection,
            transaction) =>
        {
            var result = catalog.SaveBarcode(
                connection,
                transaction,
                request.ScopeId,
                request.ProductId,
                request.Barcode);

            return result.IsSuccess
                ? Result<SavePracticeBarcodeResponse>.Success(new(result.Data.Id, result.Data.Revision), result.Message)
                : Result<SavePracticeBarcodeResponse>.FromError(result);
        },
            cancellationToken);

        #endregion
    }
}
