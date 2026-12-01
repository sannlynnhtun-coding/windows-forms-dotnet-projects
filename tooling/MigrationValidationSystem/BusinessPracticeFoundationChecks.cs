extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared;
using practice::BusinessPracticeSystem.Shared.Database;
using Turso;
using Turso.Raw.Public;
using practice::BusinessPracticeSystem.Shared.Stock;
using practice::BusinessPracticeSystem.Shared.Catalog;
using static practice::Shared.DevCode;

internal static class BusinessPracticeFoundationChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Create and validate the real provider fixture

        using var fixture = new BusinessPracticeFixture(assembly);
        var context = (PracticeContext)fixture.Context;
        var database = new PracticeDatabase(context);
        var schema = new PracticeSchema(database);

        BusinessPracticeFixture.Require(schema.Create().IsSuccess, "Atomic initial schema creation");

        BusinessPracticeFixture.Require(schema.Create().IsDuplicateRecord, "Existing workspace is not overwritten");

        using (var connection = database.Open())
        {
            BusinessPracticeFixture.Require(connection.Number(null, "PRAGMA foreign_keys") == 1, "Foreign keys enabled");

            BusinessPracticeFixture.Require(
                connection.Number(null, "SELECT MAX(Version) FROM SchemaVersion") == 5,
                "Five schema versions installed");

            connection.Apply(null, "INSERT INTO Scope VALUES('title-01/practice',1,'before','USD','UTC')");

            connection.Apply(null, "INSERT INTO Scope VALUES('title-02/practice',2,'other','USD','UTC')");

            connection.Apply(
                null,
                "INSERT INTO Product(ScopeId,ProductId,Sku,Name,Unit,UnitPriceScaled) VALUES('title-01/practice','p','A','A','unit',25000)");

            try
            {
                connection.Apply(
                    null,
                    "INSERT INTO StockBalance(ScopeId,ProductId,QuantityScaled) VALUES('title-02/practice','p',1000)");

                throw new InvalidOperationException("Cross-scope foreign key was accepted.");
            }
            catch (TursoException ex) when (ex.IsConstraintViolation())
            {
                Console.WriteLine("PASS cross-scope product cannot be referenced");
            }
        }

        #endregion

        #region Verify money and quantity precision

        BusinessPracticeFixture.Require(
            1.001m.QuantityScaled(false).Data.Value == 1001,
            "Thousandth quantities preserved");

        BusinessPracticeFixture.Require(1.001m.QuantityScaled(true).IsValidationError, "Whole units reject fractions");

        BusinessPracticeFixture.Require((-1m).QuantityScaled(false).IsValidationError, "Negative quantity rejected");

        BusinessPracticeFixture.Require(1.005m.MoneyMinor().Data.Value == 101, "Money rounds away from zero");

        BusinessPracticeFixture.Require(decimal.MaxValue.MoneyMinor().IsValidationError, "Money overflow rejected");

        #endregion

        #region Verify retry identity and rollback through the actual operation boundary

        var ledger = new OperationLedger(database);
        var id = Guid.NewGuid().ToString();
        var first = ledger.Write(
            "title-01/practice",
            id,
            "Probe",
            new
            {
                Value = 1
            },
            (connection, transaction) =>
        {
            connection.Apply(transaction, "UPDATE Scope SET Dataset='after' WHERE ScopeId='title-01/practice'");

            return Result<FoundationProbe>.Success(new(7));
        });

        BusinessPracticeFixture.Require(first.IsSuccess, "Operation mutation commits");

        var replay = ledger.Write<FoundationProbe>(
            "title-01/practice",
            id,
            "Probe",
            new
            {
                Value = 1
            },
            (
            connection,
            transaction) =>
            throw new InvalidOperationException("Replay executed the mutation twice"));

        BusinessPracticeFixture.Require(replay.IsSuccess && replay.Data.Value == 7, "Replay returns saved result");

        var changed = ledger.Write<FoundationProbe>(
            "title-01/practice",
            id,
            "Probe",
            new
            {
                Value = 2
            },
            (c, t) => Result<FoundationProbe>.Success(
            new(
            8)));

        BusinessPracticeFixture.Require(changed.IsInvalidData, "Changed operation payload is rejected");

        database.Checkpoint = point =>
        {
            if (point == "BeforeCommit")
                throw new IOException("Injected dependency failure");
        };

        var failed = ledger.Write(
            "title-01/practice",
            Guid.NewGuid().ToString(),
            "Probe",
            new
            {
                Value = 3
            },
            (c, t) =>
        {
            c.Apply(t, "UPDATE Scope SET Dataset='bad' WHERE ScopeId='title-01/practice'");

            return Result<FoundationProbe>.Success(new(9));
        });

        database.Checkpoint = null;

        using (var connection = database.Open())
        {
            var dataset = connection.Text(null, "SELECT Dataset FROM Scope WHERE ScopeId='title-01/practice'");

            BusinessPracticeFixture.Require(
                failed.IsSystemError && dataset == "after",
                "Failed commit rolls back mutation");
        }

        using var cancelled = new CancellationTokenSource();

        cancelled.Cancel();

        var beforeCancel = ledger.Write(
            "title-01/practice",
            Guid.NewGuid().ToString(),
            "Probe",
            new
            {
                Value = 4
            },
            (
            c,
            t) => Result<FoundationProbe>.Success(
            new(
            1)),
            cancelled.Token);

        BusinessPracticeFixture.Require(beforeCancel.IsBadRequest, "Cancellation before commit is not success");

        var committedId = Guid.NewGuid().ToString();

        database.Checkpoint = point =>
        {
            if (point == "AfterCommit")
                throw new IOException("Injected lost response");
        };

        var uncertain = ledger.Write(
            "title-01/practice",
            committedId,
            "Probe",
            new
            {
                Value = 5
            },
            (c, t) => Result<FoundationProbe>.Success(
            new(
            5)));

        database.Checkpoint = null;

        var recovered = ledger.Write(
            "title-01/practice",
            committedId,
            "Probe",
            new
            {
                Value = 5
            },
            (c, t) => Result<FoundationProbe>.Success(
            new(
            99)));

        BusinessPracticeFixture.Require(
            uncertain.IsSystemError && recovered.Data.Value == 5,
            "Committed response is recovered without repeating mutation");

        #endregion

        #region Exercise real stock and catalog capability boundaries

        var stock = new StockCapability();
        var received = ledger.Write(
            "title-01/practice",
            Guid.NewGuid().ToString(),
            "ReceiveProbe",
            new
            {
                Quantity = 10
            },
            (c, t) => stock.Adjust(c, t, new("title-01/practice", "p"), 10000, "Receive", Guid.Empty.ToString()));

        BusinessPracticeFixture.Require(
            received.IsDuplicateRecord,
            "Foreign operation identity cannot create orphan movements");

        var stockOperation = Guid.NewGuid().ToString();

        received = ledger.Write(
            "title-01/practice",
            stockOperation,
            "ReceiveProbe",
            new
            {
                Quantity = 10
            },
            (c, t) => stock.Adjust(c, t, new("title-01/practice", "p"), 10000, "Receive", stockOperation));

        BusinessPracticeFixture.Require(
            received.IsSuccess && received.Data.QuantityScaled == 10000,
            "Stock receive and movement commit together");

        var issueId = Guid.NewGuid().ToString();
        var shortage = ledger.Write(
            "title-01/practice",
            issueId,
            "IssueProbe",
            new
            {
                Quantity = 11
            },
            (c, t) => stock.Adjust(c, t, new("title-01/practice", "p"), -11000, "Sell", issueId));

        BusinessPracticeFixture.Require(shortage.IsValidationError, "Insufficient stock is a result without mutation");

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                stock.Balance(connection, null, new("title-01/practice", "p")) == 10000,
                "Shortage leaves stock unchanged");

        var catalog = new CatalogCapability();
        var edit = ledger.Write(
            "title-01/practice",
            Guid.NewGuid().ToString(),
            "CatalogProbe",
            new
            {
                Name = "Updated"
            },
            (c, t) => catalog.Save(
                c,
                t,
                new("title-01/practice", "p", 1, "A", "Updated", "unit", 2.5m, "Samples", true)));

        BusinessPracticeFixture.Require(edit.IsSuccess && edit.Data.Revision == 2, "Catalog edits increment revision");

        var stale = ledger.Write(
            "title-01/practice",
            Guid.NewGuid().ToString(),
            "CatalogProbe",
            new
            {
                Name = "Stale"
            },
            (c, t) => catalog.Save(c, t, new("title-01/practice", "p", 1, "A", "Stale", "unit", 2.5m, "Samples", true)));

        BusinessPracticeFixture.Require(stale.IsInvalidData, "Stale catalog edit rejected");

        using (var afterCommitCancellation = new CancellationTokenSource())
        {
            database.Checkpoint = point =>
            {
                if (point == "AfterCommit")
                    afterCommitCancellation.Cancel();
            };

            var completed = ledger.Write(
                "title-01/practice",
                Guid.NewGuid().ToString(),
                "CommittedCancellation",
                new
                {
                    Value = 10
                },
                (c, t) => Result<FoundationProbe>.Success(new(10)),
                afterCommitCancellation.Token);

            BusinessPracticeFixture.Require(completed.IsSuccess, "Cancellation after commit retains success");

            database.Checkpoint = null;
        }

        using (var blocking = database.Open())
        using (var writeLock = blocking.BeginTransaction())
        {
            blocking.Apply(writeLock, "UPDATE SchemaVersion SET AppliedAt=AppliedAt WHERE Version=1");

            var started = System.Diagnostics.Stopwatch.StartNew();
            var busy = ledger.Write(
                "title-01/practice",
                Guid.NewGuid().ToString(),
                "LockedProbe",
                new
                {
                    Value = 6
                },
                (c, t) => Result<FoundationProbe>.Success(new(6)));

            BusinessPracticeFixture.Require(
                busy.IsSystemError && started.Elapsed.TotalSeconds < 15,
                "Database contention becomes a bounded retryable failure");
        }

        #endregion

        #region Verify failed upgrade preserves the prior workspace

        using (var connection = database.Open())
        {
            using var transaction = connection.BeginTransaction();

            connection.Apply(transaction, "DELETE FROM SchemaVersion WHERE Version=5");

            connection.Apply(transaction, "DROP TABLE SyncConflict");

            connection.Apply(transaction, "DROP TABLE CatalogRevision");

            connection.Apply(transaction, "DROP TABLE BranchEvent");

            transaction.Commit();
        }

        database.Checkpoint = point => throw new IOException("Injected upgrade failure");

        BusinessPracticeFixture.Require(schema.Upgrade().IsSystemError, "Failed upgrade is reported");

        database.Checkpoint = null;

        using (var connection = database.Open())
            BusinessPracticeFixture.Require(
                connection.Number(null, "SELECT MAX(Version) FROM SchemaVersion") == 4,
                "Failed upgrade preserves prior version");

        BusinessPracticeFixture.Require(schema.Upgrade().IsSuccess, "Upgrade can retry after rollback");

        #endregion
    }
}

internal sealed record FoundationProbe(long Value);
