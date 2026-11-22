using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public sealed class PartyMaintenanceGetPracticePartiesService(PracticeDatabase database, CatalogCapability catalog)
{
    public Result<GetPracticePartiesResponse> GetPracticeParties(
        GetPracticePartiesRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the GetPracticeParties action

        if (request.Type is not ("Customer" or "Supplier" or "Vendor"))
            return Result<GetPracticePartiesResponse>.ValidationError("Choose a customer, supplier or vendor list.");

        return database.Read(
            connection => Result<GetPracticePartiesResponse>.Success(
            new(
            catalog
                .Parties(connection, null, request.ScopeId, request.Type)
                .Select(party => new PartyChoice(party.Id, party.Type, party.Reference, party.Name, party.Revision))
                .ToArray())),
            cancellationToken);

        #endregion
    }
}
