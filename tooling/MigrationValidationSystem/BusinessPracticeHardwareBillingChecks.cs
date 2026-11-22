extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Shared.Catalog;
using practice::BusinessPracticeSystem.Shared.Stock;
using practice::BusinessPracticeSystem.Features.Business.HardwareBilling;
using static practice::Shared.DevCode;

internal static class BusinessPracticeHardwareBillingChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Seed distinct hardware units in a disposable store

        using var fixture = new BusinessPracticeFixture(assembly);
        var database = new PracticeDatabase((PracticeContext)fixture.Context);

        BusinessPracticeFixture.Require(
            new PracticeFixtures(database, new PracticeSchema(database)).Create().IsSuccess,
            "Hardware fixture created");

        var scope = database.Context.Scope(10);
        var catalog = new CatalogCapability();
        var posting = new SalePosting(catalog, new StockCapability());
        var checkout = new HardwareBillingCompleteHardwareSaleService(
            database,
            new OperationLedger(database),
            catalog,
            posting);
        var request = new CompleteHardwareSaleRequest(
            scope,
            Guid.NewGuid().ToString(),
            new[]
        {
            new HardwareSaleLine(PracticeFixtures.ProductA, 1, 2.5m), new HardwareSaleLine(
                PracticeFixtures.ProductB,
                1,
                1)
        },
            0,
            10,
            database.Context.BusinessDate);

        #endregion

        #region Verify units, rounding, failure, retry and restart

        var sale = checkout.CompleteHardwareSale(request);

        BusinessPracticeFixture.Require(
            sale.IsSuccess && sale.Data.Receipt.Total == 9.25m
            && sale.Data.Receipt.Change == .75m,
            "Hardware total preserves fractional measured units");

        BusinessPracticeFixture.Require(
            sale.Data.Receipt.Lines[0].Unit == "m"
            && sale.Data.Receipt.Lines[1].Unit == "piece",
            "Receipt preserves distinct unit snapshots");

        BusinessPracticeFixture.Require(
            checkout.CompleteHardwareSale(request).Data.Receipt.SaleId == sale.Data.Receipt.SaleId,
            "Hardware replay does not duplicate sale");

        BusinessPracticeFixture.Require(
            checkout
            .CompleteHardwareSale(
            request with
            {
                OperationId = Guid
            .NewGuid()
            .ToString(),
                Lines = new[] { new HardwareSaleLine(
            PracticeFixtures.ProductA,
            1,
            .0001m) }
            })
            .IsValidationError,
            "Unsupported quantity precision rejected");

        BusinessPracticeFixture.Require(
            checkout
            .CompleteHardwareSale(
            request with
            {
                OperationId = Guid
            .NewGuid()
            .ToString(),
                Lines = new[] { new HardwareSaleLine(
            PracticeFixtures.ProductB,
            1,
            .5m) }
            })
            .IsValidationError,
            "Whole hardware items reject fractional count");

        database.Checkpoint = point =>
        {
            if (point == "AfterSaleHeader")
                throw new IOException("Injected hardware failure");
        };

        BusinessPracticeFixture.Require(
            checkout
            .CompleteHardwareSale(
            request with
            {
                OperationId = Guid
            .NewGuid()
            .ToString()
            })
            .IsSystemError,
            "Hardware dependency failure reported");

        database.Checkpoint = null;

        var reopened = new HardwareBillingShowHardwareBillingService(
            new PracticeDatabase(database.Context),
            catalog,
            posting).ShowHardwareBilling(
            new(
            scope));

        BusinessPracticeFixture.Require(
            reopened.IsSuccess && reopened.Data.Receipts.Count == 1
            && reopened.Data.Receipts[0].Total == 9.25m,
            "Hardware receipt survives reopen and failed mutation");

        #endregion
    }
}
