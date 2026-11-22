using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public sealed class PartyMaintenanceSavePracticePartyService(OperationLedger ledger, CatalogCapability catalog)
{
    public Result<SavePracticePartyResponse> SavePracticeParty(
        SavePracticePartyRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the SavePracticeParty action

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(SavePracticeParty),
            request,
            (
            connection,
            transaction) =>
        {
            var saved = catalog.SaveParty(
                connection,
                transaction,
                new(
                request.ScopeId,
                request.PartyId,
                request.ExpectedRevision,
                request.Type,
                request.Reference,
                request.Name));

            return saved.IsSuccess
                ? Result<SavePracticePartyResponse>.Success(new(saved.Data.Id, saved.Data.Revision), saved.Message)
                : Result<SavePracticePartyResponse>.FromError(saved);
        },
            cancellationToken);

        #endregion
    }
}
