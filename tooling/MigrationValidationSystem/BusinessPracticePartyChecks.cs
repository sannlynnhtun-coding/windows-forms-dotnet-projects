extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Shared.Catalog;
using practice::BusinessPracticeSystem.Features.Catalog.PartyMaintenance;
using static practice::Shared.DevCode;

internal static class BusinessPracticePartyChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Verify scoped party identity and immutable action contracts

        using var fixture = new BusinessPracticeFixture(assembly);
        var database = new PracticeDatabase((PracticeContext)fixture.Context);
        var created = new PracticeFixtures(database, new PracticeSchema(database)).Create();

        BusinessPracticeFixture.Require(created.IsSuccess, "Party fixture created");

        var save = new PartyMaintenanceSavePracticePartyService(new OperationLedger(database), new CatalogCapability());
        var get = new PartyMaintenanceGetPracticePartiesService(database, new CatalogCapability());
        var request = new SavePracticePartyRequest(
            "title-08/practice",
            Guid.NewGuid().ToString(),
            null,
            0,
            "Customer",
            "CUSTOMER-001",
            "Fictional customer");
        var first = save.SavePracticeParty(request);

        BusinessPracticeFixture.Require(
            first.IsSuccess && first.Data.Revision == 1,
            "Fictional customer saved with revision");

        var replay = save.SavePracticeParty(request);

        BusinessPracticeFixture.Require(
            replay.IsSuccess && replay.Data.PartyId == first.Data.PartyId,
            "Party replay returns same identity");

        var duplicateRequest = request with
        {
            OperationId = Guid.NewGuid().ToString()
        };
        var duplicate = save.SavePracticeParty(duplicateRequest);

        BusinessPracticeFixture.Require(duplicate.IsDuplicateRecord, "Duplicate reference rejected within party type");

        BusinessPracticeFixture.Require(
            save
            .SavePracticeParty(
            request with
            {
                OperationId = Guid.NewGuid().ToString(),
                PartyId = first.Data.PartyId,
                ExpectedRevision = 0
            })
            .IsInvalidData,
            "Stale party edit rejected");

        BusinessPracticeFixture.Require(
            save
            .SavePracticeParty(
            request with
            {
                OperationId = Guid.NewGuid().ToString(),
                Name = " "
            })
            .IsValidationError,
            "Blank party name rejected");

        BusinessPracticeFixture.Require(
            save
            .SavePracticeParty(
            request with
            {
                OperationId = Guid.NewGuid().ToString(),
                ScopeId = "title-18/practice",
                Type = "Supplier"
            })
            .IsSuccess,
            "Independent supplier scope permits its own reference");

        var selected = get.GetPracticeParties(new("title-08/practice", "Customer"));

        BusinessPracticeFixture.Require(
            selected.IsSuccess && selected.Data.Parties.Count == 1
            && selected.Data.Parties[0].Name == "Fictional customer",
            "Scoped party lookup excludes other title records");

        using var connection = database.Open();

        BusinessPracticeFixture.Require(
            connection.Number(null, "SELECT COUNT(*) FROM Party") == 2,
            "Only successful distinct party records persist");

        #endregion
    }
}
