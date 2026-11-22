extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Shared.Catalog;
using practice::BusinessPracticeSystem.Shared.Stock;
using practice::BusinessPracticeSystem.Features.Business.SupermarketCheckout;
using static practice::Shared.DevCode;

internal static class BusinessPracticeSupermarketCheckoutChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Create a fresh actual SQLite checkout fixture

        using var fixture = new BusinessPracticeFixture(assembly);
        var context = (PracticeContext)fixture.Context;
        var database = new PracticeDatabase(context);
        var created = new PracticeFixtures(database, new PracticeSchema(database)).Create();

        BusinessPracticeFixture.Require(created.IsSuccess, "Title-1 fixture is created");

        var ledger = new OperationLedger(database);
        var catalog = new CatalogCapability();
        var stock = new StockCapability();
        var checkout = new SupermarketCheckoutCompleteSupermarketSaleService(
            database,
            ledger,
            catalog,
            new SalePosting(
            catalog,
            stock));
        var view = new SupermarketCheckoutShowSupermarketCheckoutService(
            database,
            catalog,
            new SalePosting(
            catalog,
            stock));
        var scope = context.Scope(1);
        var lines = new[] { new SupermarketSaleLine(PracticeFixtures.ProductA, 1, 2), new SupermarketSaleLine(
            PracticeFixtures.ProductB,
            1,
            1) };
        var request = new CompleteSupermarketSaleRequest(
            scope,
            Guid.NewGuid().ToString(),
            lines,
            0,
            10,
            context.BusinessDate);

        #endregion

        #region Check receipt, stock, idempotency and immutable history

        var result = checkout.CompleteSupermarketSale(request);

        BusinessPracticeFixture.Require(
            result.IsSuccess && result.Data.Receipt.Total == 8
            && result.Data.Receipt.Change == 2,
            "Fixture sale total 8.00 and change 2.00");

        var replay = checkout.CompleteSupermarketSale(request);

        BusinessPracticeFixture.Require(
            replay.IsSuccess && replay.Data.Receipt.SaleId == result.Data.Receipt.SaleId,
            "Retry returns the original receipt");

        BusinessPracticeFixture.Require(
            checkout
                .CompleteSupermarketSale(
                request with
                {
                    Tender = 20
                })
                .IsInvalidData,
            "Changed retry input is rejected");

        using (var connection = database.Open())
        {
            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, PracticeFixtures.ProductA)) == 8000,
                "A stock decremented once to 8");

            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, PracticeFixtures.ProductB)) == 4000,
                "B stock decremented once to 4");

            BusinessPracticeFixture.Require(
                connection.Number(null, "SELECT COUNT(*) FROM Sale") == 1,
                "One completed sale is stored");
        }

        var edited = ledger.Write(
            scope,
            Guid.NewGuid().ToString(),
            "PriceEdit",
            new
            {
                Price = 9
            },
            (c, t) =>
            catalog.Save(
                c,
                t,
                new(
                scope,
                PracticeFixtures.ProductA,
                1,
                "A",
                "Sample product A",
                "unit",
                9,
                "Samples",
                true)));

        BusinessPracticeFixture.Require(edited.IsSuccess, "Catalog price change is saved");

        var old = new SupermarketCheckoutShowSupermarketCheckoutService(
            new PracticeDatabase(context),
            catalog,
            new SalePosting(
            catalog,
            stock)).ShowSupermarketCheckout(
            new(
            scope));

        BusinessPracticeFixture.Require(
            old.IsSuccess && old.Data.Receipts.Single().Lines[0].UnitPrice == 2.5m
            && old
            .Data
            .Receipts
            .Single()
            .Total == 8,
            "Reopened receipt retains the original historical price and total");

        BusinessPracticeFixture.Require(
            checkout.CompleteSupermarketSale(request).IsSuccess,
            "Committed retry still succeeds after catalog price changed");

        BusinessPracticeFixture.Require(
            checkout
            .CompleteSupermarketSale(
            request with
            {
                OperationId = Guid
            .NewGuid()
            .ToString()
            })
            .IsInvalidData,
            "A stale cart requires a refreshed price confirmation");

        #endregion

        #region Exercise validation, partial-write failure and retry recovery

        var current = new CompleteSupermarketSaleRequest(
            scope,
            Guid.NewGuid().ToString(),
            new[] { new SupermarketSaleLine(PracticeFixtures.ProductA, 2, 1) },
            0,
            10,
            context.BusinessDate);

        BusinessPracticeFixture.Require(
            checkout
                .CompleteSupermarketSale(
                current with
                {
                    Tender = 0
                })
                .IsValidationError,
            "Insufficient tender is rejected");

        BusinessPracticeFixture.Require(
            checkout
            .CompleteSupermarketSale(
            current with
            {
                Lines = new[] { new SupermarketSaleLine(
            PracticeFixtures.ProductA,
            2,
            1000) }
            })
            .IsValidationError,
            "Insufficient stock is rejected");

        BusinessPracticeFixture.Require(
            checkout
            .CompleteSupermarketSale(
                current with
                {
                    ScopeId = context.Scope(2)
                })
            .IsInvalidData,
            "Checkout rejects a foreign title scope");

        database.Checkpoint = point =>
        {
            if (point == "AfterSaleHeader")
                throw new IOException("Injected sale write failure");
        };

        var failed = checkout.CompleteSupermarketSale(current);

        database.Checkpoint = null;

        using (var connection = database.Open())
        {
            BusinessPracticeFixture.Require(
                failed.IsSystemError
                && connection.Number(null, "SELECT COUNT(*) FROM Sale") == 1,
                "Injected partial-sale failure leaves no header or receipt");

            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, PracticeFixtures.ProductA)) == 8000,
                "Failed sale preserves stock");
        }

        database.Checkpoint = point =>
        {
            if (point == "AfterCommit")
                throw new IOException("Injected lost confirmation");
        };

        BusinessPracticeFixture.Require(
            checkout.CompleteSupermarketSale(current).IsSystemError,
            "Lost response does not falsely claim no payment");

        database.Checkpoint = null;

        var recovered = checkout.CompleteSupermarketSale(current);

        BusinessPracticeFixture.Require(
            recovered.IsSuccess && recovered.Data.Receipt.Total == 9,
            "Retry recovers the committed sale");

        using (var connection = database.Open())
        {
            BusinessPracticeFixture.Require(
                connection.Number(null, "SELECT COUNT(*) FROM Sale") == 2
                && stock.Balance(
                connection,
                null,
                new(
                scope,
                PracticeFixtures.ProductA)) == 7000,
                "Recovered payment did not post twice");
        }

        using var cancelled = new CancellationTokenSource();

        cancelled.Cancel();

        BusinessPracticeFixture.Require(
            checkout
            .CompleteSupermarketSale(
            current with
            {
                OperationId = Guid
            .NewGuid()
            .ToString()
            },
            cancelled.Token)
            .IsBadRequest,
            "Cancelled checkout does not mutate state");

        var final = view.ShowSupermarketCheckout(new(scope));

        BusinessPracticeFixture.Require(
            final.IsSuccess && final.Data.Receipts.Count == 2,
            "Saved receipts remain available from the starting workflow");

        #endregion
    }
}
