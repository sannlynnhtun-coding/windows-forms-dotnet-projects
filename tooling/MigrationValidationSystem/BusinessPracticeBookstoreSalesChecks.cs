extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Shared.Catalog;
using practice::BusinessPracticeSystem.Shared.Stock;
using static practice::Shared.DevCode;

internal static class BusinessPracticeBookstoreSalesChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Prepare explicit contracts and an actual SQLite workspace

        using var fixture = new BusinessPracticeFixture(assembly);
        var database = new PracticeDatabase((PracticeContext)fixture.Context);

        BusinessPracticeFixture.Require(
            new PracticeFixtures(database, new PracticeSchema(database)).Create().IsSuccess,
            "Bookstore workspace created");

        var catalog = new CatalogCapability();
        var stock = new StockCapability();
        var ledger = new OperationLedger(database);
        var posting = new SalePosting(catalog, stock);
        const string prefix = "Features.Business.BookstoreSales.";

        object Request(string action, params object[] values) => fixture.New(prefix + action + "Request", values);

        object Service(string action, params object[] dependencies) => fixture.New(
            prefix + "BookstoreSales" + action + "Service",
            dependencies);

        dynamic Call(object target, string action, object request, CancellationToken token = default) => fixture.Call(
            target,
            action,
            request,
            token);

        var save = Service("SaveBookstoreBook", database, ledger, catalog);
        var receive = Service("ReceiveBookstoreStock", database, ledger, stock);
        var complete = Service("CompleteBookstoreSale", database, ledger, posting);
        var show = Service("ShowBookstoreSales", database);
        var history = Service("GetBookstoreSales", database, posting);
        var scope = database.Context.Scope(12);

        object Book(
            string sku,
            string title,
            string author,
            decimal price,
            string id = null,
            long revision = 0,
            string operation = null) =>
            Request(
                "SaveBookstoreBook",
                scope,
                operation ?? Guid.NewGuid().ToString(),
                id,
                revision,
                sku,
                title,
                author,
                null,
                null,
                price,
                true);

        object Receive(string id, decimal quantity, string operation = null) => Request(
            "ReceiveBookstoreStock",
            scope,
            operation ?? Guid
            .NewGuid()
            .ToString(),
            id,
            quantity);

        string firstId = "";
        string secondId = "";

        object Sale(string operation, decimal quantityA, decimal quantityB, long revision = 1)
        {
            var lineType = assembly.GetType("BusinessPracticeSystem." + prefix + "BookstoreSaleLine", true);
            var lines = Array.CreateInstance(lineType, 2);

            lines.SetValue(Activator.CreateInstance(lineType, new object[] { firstId, revision, quantityA }), 0);

            lines.SetValue(Activator.CreateInstance(lineType, new object[] { secondId, 1L, quantityB }), 1);

            return Request("CompleteBookstoreSale", scope, operation, lines, 0m, 100m, database.Context.BusinessDate);
        }

        #endregion

        #region Create books with mandatory title and author and optional metadata

        dynamic first = Call(save, "SaveBookstoreBook", Book("TEST-A", "Fictional Atlas", "Ada Example", 2.5m));
        dynamic second = Call(save, "SaveBookstoreBook", Book("TEST-B", "Fictional Stories", "Bo Example", 3m));

        BusinessPracticeFixture.Require(
            first.IsSuccess && second.IsSuccess,
            "Two distinct books saved with optional ISBN and publisher omitted");

        firstId = first.Data.ProductId;

        secondId = second.Data.ProductId;

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", Book("BAD-T", " ", "Author", 1))
            .IsValidationError,
            "Missing book title rejected");

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", Book("BAD-A", "Title", " ", 1))
            .IsValidationError,
            "Missing book author rejected");

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", Book("TEST-A", "Duplicate", "Author", 1))
            .IsDuplicateRecord,
            "Duplicate book SKU rejected atomically");

        BusinessPracticeFixture.Require(
            Call(
            save,
            "SaveBookstoreBook",
            Book("TEST-A", "Stale", "Author", 1, firstId, 0))
            .IsInvalidData,
            "Stale metadata edit rejected");

        #endregion

        #region Receive whole copies exactly once and reject invalid or failed stock writes

        var receiptRequest = Receive(firstId, 5);
        dynamic received = Call(receive, "ReceiveBookstoreStock", receiptRequest);

        BusinessPracticeFixture.Require(
            received.IsSuccess && received.Data.Copies == 5m,
            "Receiving stock returns the new book balance");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", receiptRequest).Data.Copies == 5m,
            "Receipt replay does not receive twice");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", Receive(secondId, 4)).IsSuccess,
            "Second book receives independently");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", Receive(firstId, .5m)).IsValidationError,
            "Fractional book copy rejected");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", Receive(firstId, 0)).IsValidationError,
            "Zero receipt rejected");

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", Receive("unknown", 1)).IsNotFound,
            "Unknown book receipt rejected");

        database.Checkpoint = point =>
        {
            if (point == "BeforeCommit")
                throw new IOException("Injected book stock failure");
        };

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", Receive(firstId, 2)).IsSystemError,
            "Stock dependency failure reported");

        database.Checkpoint = null;

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, firstId)) == 5000,
                "Failed receive rolled back balance and movement");

        #endregion

        #region Sell distinct books with immutable receipts and reliable operation identities

        var operation = Guid.NewGuid().ToString();
        var saleRequest = Sale(operation, 2, 1);
        dynamic sale = Call(complete, "CompleteBookstoreSale", saleRequest);

        BusinessPracticeFixture.Require(
            sale.IsSuccess && sale.Data.Receipt.Total == 8m,
            "Distinct books sell with exact 8.00 total");

        var receipt = (SaleReceipt)sale.Data.Receipt;

        BusinessPracticeFixture.Require(
            receipt.Lines[0].Name == "Fictional Atlas"
            && receipt.Lines[1].Name == "Fictional Stories",
            "Receipt retains distinct book titles");

        BusinessPracticeFixture.Require(
            Call(complete, "CompleteBookstoreSale", saleRequest).Data.Receipt.SaleId == receipt.SaleId,
            "Sale replay returns original receipt");

        BusinessPracticeFixture.Require(
            Call(complete, "CompleteBookstoreSale", Sale(operation, 1, 1)).IsInvalidData,
            "Changed operation payload rejected");

        BusinessPracticeFixture.Require(
            Call(complete, "CompleteBookstoreSale", Sale(Guid.NewGuid().ToString(), 1, 99))
            .IsValidationError,
            "Insufficient second-book copies rejected");

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, firstId)) == 3000
                && stock.Balance(
                connection,
                null,
                new(
                scope,
                secondId)) == 3000,
                "Failed multi-book sale preserves both balances");

        database.Checkpoint = point =>
        {
            if (point == "AfterSaleHeader")
                throw new IOException("Injected book sale failure");
        };

        BusinessPracticeFixture.Require(
            Call(complete, "CompleteBookstoreSale", Sale(Guid.NewGuid().ToString(), 1, 1))
            .IsSystemError,
            "Sale dependency failure reported");

        database.Checkpoint = null;

        var cancelled = new CancellationToken(true);

        BusinessPracticeFixture.Require(
            Call(
            complete,
            "CompleteBookstoreSale",
            Sale(Guid.NewGuid().ToString(), 1, 1),
            cancelled)
            .IsBadRequest,
            "Cancelled book sale does not commit");

        #endregion

        #region Reopen metadata and filter historical sales independently of current prices

        var edited = Book("TEST-A", "Revised Atlas", "Updated Author", 9m, firstId, 1);

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", edited).IsSuccess,
            "Book metadata and current price updated together");

        BusinessPracticeFixture.Require(
            Call(complete, "CompleteBookstoreSale", Sale(Guid.NewGuid().ToString(), 1, 1))
            .IsInvalidData,
            "Stale book cart needs new price confirmation");

        var reopened = new PracticeDatabase(database.Context);
        dynamic books = Call(
            Service("ShowBookstoreSales", reopened),
            "ShowBookstoreSales",
            Request(
            "ShowBookstoreSales",
            scope,
            "TEST-"));

        BusinessPracticeFixture.Require(books.IsSuccess && books.Data.Books.Count == 2, "Book search survives reopen");

        BusinessPracticeFixture.Require(
            books.Data.Books[0].Title == "Revised Atlas"
            && books.Data.Books[0].Author == "Updated Author"
            && books.Data.Books[0].Copies == 3m,
            "Reopened first book retains its own metadata and balance");

        BusinessPracticeFixture.Require(
            books.Data.Books[1].Title == "Fictional Stories"
            && books.Data.Books[1].Author == "Bo Example"
            && books.Data.Books[1].Copies == 3m,
            "Reopened second book remains independent");

        dynamic sales = Call(
            history,
            "GetBookstoreSales",
            Request(
            "GetBookstoreSales",
            scope,
            database.Context.BusinessDate));

        BusinessPracticeFixture.Require(
            sales.IsSuccess && sales.Data.Receipts.Count == 1
            && sales.Data.Receipts[0].Total == 8m
            && sales.Data.Receipts[0].Lines[0].Name == "Fictional Atlas",
            "Historical price and title remain unchanged after edit and failed writes");

        BusinessPracticeFixture.Require(
            Call(
            history,
            "GetBookstoreSales",
            Request(
            "GetBookstoreSales",
            scope,
            database.Context.BusinessDate.AddDays(
            1)))
            .Data
            .Receipts
            .Count == 0,
            "Date filter excludes other business dates");

        BusinessPracticeFixture.Require(
            Call(
            show,
            "ShowBookstoreSales",
            Request(
            "ShowBookstoreSales",
            database.Context.Scope(
            1),
            ""))
            .IsInvalidData,
            "Bookstore rejects another title scope");

        using (var connection = reopened.Open())
            BusinessPracticeFixture.Require(
                connection.Number(
                null,
                "SELECT COUNT(*) FROM BookMetadata WHERE ScopeId=@s AND ProductId IN (@a,@b)",
                ("@s", scope),
                ("@a", firstId),
                ("@b", secondId)) == 2,
                "Only complete metadata records persist");

        #endregion

        #region Recover interrupted writes and retain optional fields and pending UI intent

        var optionalRequest = Request(
            "SaveBookstoreBook",
            scope,
            Guid.NewGuid().ToString(),
            null,
            0L,
            "OPTIONAL",
            "Optional Fields",
            "Example Author",
            "PRACTICE-ISBN",
            "Example Publisher",
            1m,
            true);
        dynamic optional = Call(save, "SaveBookstoreBook", optionalRequest);

        BusinessPracticeFixture.Require(optional.IsSuccess, "Optional metadata book saved");

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", optionalRequest).Data.ProductId == optional.Data.ProductId,
            "Book save replay returns original identity");

        dynamic optionalBooks = Call(show, "ShowBookstoreSales", Request("ShowBookstoreSales", scope, "PRACTICE-ISBN"));

        BusinessPracticeFixture.Require(
            optionalBooks.Data.Books.Count == 1
            && optionalBooks.Data.Books[0].Isbn == "PRACTICE-ISBN"
            && optionalBooks.Data.Books[0].Publisher == "Example Publisher",
            "ISBN search and optional publisher persist");

        database.Checkpoint = point =>
        {
            if (point == "AfterBookProduct")
                throw new IOException("Injected metadata failure");
        };

        BusinessPracticeFixture.Require(
            Call(save, "SaveBookstoreBook", Book("FAILED", "Not committed", "Author", 1))
            .IsSystemError,
            "Failure between product and metadata is reported");

        database.Checkpoint = null;

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                connection.Number(
                null,
                "SELECT COUNT(*) FROM Product WHERE ScopeId=@s AND Sku='FAILED'",
                ("@s", scope)) == 0,
                "Metadata failure leaves no orphan catalog product");

        var uncertainReceive = Receive(firstId, 1);

        database.Checkpoint = point =>
        {
            if (point == "AfterCommit")
                throw new IOException("Lost stock receipt response");
        };

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", uncertainReceive).IsSystemError,
            "Interrupted committed receipt response is reported as uncertain");

        database.Checkpoint = null;

        BusinessPracticeFixture.Require(
            Call(receive, "ReceiveBookstoreStock", uncertainReceive).Data.Copies == 4m,
            "Receipt retry recovers committed outcome");

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new(scope, firstId)) == 4000,
                "Lost response retry receives copies only once");

        var envelope = assembly.GetType("BusinessPracticeSystem." + prefix + "BookstoreConfirmationState");

        if (envelope is null)
            throw new InvalidOperationException("Required pending bookstore confirmation is missing.");

        {
            var retained = Activator.CreateInstance(envelope, new object[] { optionalRequest, null, null });
            var json = System.Text.Json.JsonSerializer.Serialize(retained, envelope);
            var recovered = System.Text.Json.JsonSerializer.Deserialize(json, envelope);
            var valid = envelope.GetMethod("Matches", BindingFlags.Instance | BindingFlags.NonPublic);

            BusinessPracticeFixture.Require(
                (bool)valid.Invoke(recovered, new object[] { scope }),
                "Pending bookstore confirmation survives serialization without auto-submission");
        }

        #endregion
    }
}
