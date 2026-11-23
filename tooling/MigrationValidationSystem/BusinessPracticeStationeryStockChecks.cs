extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Shared.Catalog;
using practice::BusinessPracticeSystem.Shared.Stock;
using static practice::Shared.DevCode;

internal static class BusinessPracticeStationeryStockChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Prepare actual scoped products and explicit action contracts

        using var fixture = new BusinessPracticeFixture(assembly);
        var database = new PracticeDatabase((PracticeContext)fixture.Context);

        BusinessPracticeFixture.Require(
            new PracticeFixtures(database, new PracticeSchema(database)).Create().IsSuccess,
            "Stationery workspace created");

        var scope = database.Context.Scope(14);
        var catalog = new CatalogCapability();
        var stock = new StockCapability();
        var ledger = new OperationLedger(database);
        var product = ledger.Write(
            scope,
            Guid.NewGuid().ToString(),
            "TestProduct",
            "fixture",
            (c, t) => catalog.Save(
            c,
            t,
            new(
            scope,
            null,
            0,
            "TEST-PEN",
            "Fictional pen",
            "piece",
            1,
            "Stationery",
            true)));

        BusinessPracticeFixture.Require(product.IsSuccess, "Scoped stationery product saved");

        var id = product.Data.Id;

        using (var c = database.Open())
            c.Apply(
                null,
                "INSERT INTO StockBalance(ScopeId,ProductId,QuantityScaled) VALUES(@s,@p,5000)",
                ("@s", scope),
                ("@p", id));

        const string prefix = "Features.Business.StationeryStock.";

        object Request(string action, params object[] values) => fixture.New(prefix + action + "Request", values);

        object Service(string action, params object[] values) => fixture.New(
            prefix + "StationeryStock" + action + "Service",
            values);

        dynamic Call(object service, string action, object request, CancellationToken token = default) => fixture.Call(
            service,
            action,
            request,
            token);

        var set = Service("SetStationeryReorderLevel", database, ledger, catalog);
        var issue = Service("IssueStationeryStock", database, ledger, catalog, stock);
        var receive = Service("ReceiveStationeryStock", database, ledger, catalog, stock);
        var low = Service("GetStationeryLowStock", database, catalog, stock);
        var show = Service("ShowStationeryStock", database, catalog, stock);

        object Threshold(decimal value, long revision, string operation = null) => Request(
            "SetStationeryReorderLevel",
            scope,
            operation ?? Guid
            .NewGuid()
            .ToString(),
            id,
            revision,
            value);

        object Move(string action, decimal quantity, string operation = null, string reference = "PRACTICE-REF") => Request(
            action,
            scope,
            operation ?? Guid
            .NewGuid()
            .ToString(),
            id,
            quantity,
            reference);

        dynamic Low() => Call(low, "GetStationeryLowStock", Request("GetStationeryLowStock", scope));

        #endregion

        #region Persist thresholds and verify the strict comparison through issue and receipt

        var thresholdRequest = Threshold(4, 1);
        dynamic threshold = Call(set, "SetStationeryReorderLevel", thresholdRequest);

        BusinessPracticeFixture.Require(
            threshold.IsSuccess && threshold.Data.ReorderLevel == 4m
            && threshold.Data.Revision == 2,
            "Threshold is saved with new revision");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", thresholdRequest).Data.Revision == 2,
            "Threshold replay returns original revision");

        BusinessPracticeFixture.Require(Low().Data.Products.Count == 0, "Balance five is not low at threshold four");

        var issueRequest = Move("IssueStationeryStock", 2);
        dynamic issued = Call(issue, "IssueStationeryStock", issueRequest);

        BusinessPracticeFixture.Require(
            issued.IsSuccess && issued.Data.Movement.Balance == 3m
            && issued.Data.Movement.Reference == "PRACTICE-REF",
            "Issue posts copies and preserves supplied reference");

        BusinessPracticeFixture.Require(
            Low().Data.Products.Count == 1 && Low().Data.Products[0].Available == 3m,
            "Balance three is flagged below four");

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", issueRequest).Data.Movement.Balance == 3m,
            "Issue replay does not issue twice");

        var receiveRequest = Move("ReceiveStationeryStock", 2);

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", receiveRequest).Data.Movement.Balance == 5m,
            "Receive restores balance five");

        BusinessPracticeFixture.Require(Low().Data.Products.Count == 0, "Receipt removes low stock flag");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", receiveRequest).Data.Movement.Balance == 5m,
            "Receipt replay does not receive twice");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(5, 2)).IsSuccess
            && Low()
            .Data
            .Products
            .Count == 0,
            "Equality to threshold is not low");

        var reopened = Service("ShowStationeryStock", new PracticeDatabase(database.Context), catalog, stock);
        dynamic reopenedRows = Call(reopened, "ShowStationeryStock", Request("ShowStationeryStock", scope, "TEST-PEN"));

        BusinessPracticeFixture.Require(
            reopenedRows.IsSuccess && reopenedRows.Data.Products[0].ReorderLevel == 5m
            && reopenedRows.Data.Products[0].OnHand == 5m,
            "Threshold and balance survive reopen");

        #endregion

        #region Reject bad requests and leave prior state unchanged on failures

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(-1, 3)).IsValidationError,
            "Negative threshold rejected");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(.0001m, 3)).IsValidationError,
            "Unsupported threshold precision rejected");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(8, 1)).IsInvalidData,
            "Stale threshold edit rejected");

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", Move("IssueStationeryStock", 6))
            .IsValidationError,
            "Insufficient stock issue rejected");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", Move("ReceiveStationeryStock", -1))
            .IsValidationError,
            "Negative receipt rejected");

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", Move("IssueStationeryStock", 0))
            .IsValidationError,
            "Zero issue rejected");

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", Move("IssueStationeryStock", .5m))
            .IsValidationError,
            "Fractional whole item issue rejected");

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", Move("IssueStationeryStock", 1, null, " "))
            .IsValidationError,
            "Blank movement reference rejected");

        var foreign = Request("ShowStationeryStock", database.Context.Scope(1), "");

        BusinessPracticeFixture.Require(
            Call(show, "ShowStationeryStock", foreign).IsInvalidData,
            "Foreign title scope rejected");

        var unknown = Request("ReceiveStationeryStock", scope, Guid.NewGuid().ToString(), "unknown", 1m, "REF");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", unknown).IsNotFound,
            "Unknown product receipt rejected");

        database.Checkpoint = point =>
        {
            if (point == "BeforeCommit")
                throw new IOException("Injected stationery commit failure");
        };

        BusinessPracticeFixture.Require(
            Call(issue, "IssueStationeryStock", Move("IssueStationeryStock", 1)).IsSystemError,
            "Movement dependency failure reported");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(8, 3)).IsSystemError,
            "Threshold dependency failure reported");

        database.Checkpoint = null;

        dynamic unchanged = Call(show, "ShowStationeryStock", Request("ShowStationeryStock", scope, "TEST-PEN"));

        BusinessPracticeFixture.Require(
            unchanged.Data.Products[0].OnHand == 5m
            && unchanged.Data.Products[0].ReorderLevel == 5m
            && unchanged.Data.Products[0].Revision == 3,
            "Failed writes roll back stock threshold and revision");

        var cancelled = new CancellationToken(true);

        BusinessPracticeFixture.Require(
            Call(
            receive,
            "ReceiveStationeryStock",
            Move("ReceiveStationeryStock", 1),
            cancelled)
            .IsBadRequest,
            "Cancelled receive does not commit");

        #endregion

        #region Recover a committed response and compare available rather than gross stock

        var uncertain = Move("ReceiveStationeryStock", 1);

        database.Checkpoint = point =>
        {
            if (point == "AfterCommit")
                throw new IOException("Lost stationery response");
        };

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", uncertain).IsSystemError,
            "Committed response interruption is uncertain");

        database.Checkpoint = null;

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveStationeryStock", uncertain).Data.Movement.Balance == 6m,
            "Retry recovers committed receipt exactly once");

        using (var c = database.Open())
        {
            BusinessPracticeFixture.Require(
                stock.Balance(c, null, new(scope, id)) == 6000,
                "Recovered receipt did not double-post stock");

            c.Apply(
                null,
                "INSERT INTO FulfillmentOrder(ScopeId,ExternalStore,ExternalOrderId,SourceHash,LinesJson,State,Revision) VALUES(@s,'TEST','ORDER','hash','[]','Imported',1)",
                ("@s", scope));

            c.Apply(
                null,
                "INSERT INTO Reservation(ScopeId,ReservationId,ExternalStore,ExternalOrderId,ProductId,QuantityScaled,State) VALUES(@s,'reservation','TEST','ORDER',@p,2000,'Active')",
                ("@s", scope),
                ("@p", id));
        }

        BusinessPracticeFixture.Require(
            Low().Data.Products.Count == 1 && Low().Data.Products[0].OnHand == 6m
            && Low()
            .Data
            .Products[0]
            .Available == 4m,
            "Reserved copies reduce available quantity for low stock");

        BusinessPracticeFixture.Require(
            Call(set, "SetStationeryReorderLevel", Threshold(0, 3)).IsSuccess
            && Low()
            .Data
            .Products
            .Count == 0,
            "Zero threshold is allowed and does not flag nonnegative availability");

        #endregion

        #region Verify retry identity, unavailable reads and serialized UI recovery

        var receiveOperation = (string)receiveRequest.GetType().GetProperty("OperationId").GetValue(receiveRequest);

        BusinessPracticeFixture.Require(
            Call(
            receive,
            "ReceiveStationeryStock",
            Move(
            "ReceiveStationeryStock",
            3,
            receiveOperation))
            .IsInvalidData,
            "Changed receipt payload cannot reuse a committed identity");

        BusinessPracticeFixture.Require(
            Call(
            issue,
            "IssueStationeryStock",
            Move(
            "IssueStationeryStock",
            2,
            receiveOperation))
            .IsInvalidData,
            "Another action cannot reuse the receipt identity");

        var absentContext = database.Context with
        {
            Workspace = "not-created"
        };
        var absentRead = Service("ShowStationeryStock", new PracticeDatabase(absentContext), catalog, stock);

        BusinessPracticeFixture.Require(
            Call(absentRead, "ShowStationeryStock", Request("ShowStationeryStock", scope, ""))
            .IsSystemError,
            "Unavailable practice store is a read failure result");

        var envelope = assembly.GetType("BusinessPracticeSystem." + prefix + "StationeryConfirmationState");

        if (envelope is null)
            throw new InvalidOperationException("Required stationery pending state is missing.");

        var retained = Activator.CreateInstance(envelope, new object[] { thresholdRequest, null, null });
        var json = System.Text.Json.JsonSerializer.Serialize(retained, envelope);
        var recovered = System.Text.Json.JsonSerializer.Deserialize(json, envelope);
        var valid = envelope.GetMethod("Matches", BindingFlags.Instance | BindingFlags.NonPublic);

        BusinessPracticeFixture.Require(
            (bool)valid.Invoke(recovered, new object[] { scope }),
            "Retained stationery intent survives serialization without automatic submission");

        #endregion
    }
}
