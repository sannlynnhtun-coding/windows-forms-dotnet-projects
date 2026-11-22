extern alias practice;
using System.Reflection;
using practice::BusinessPracticeSystem.Shared;
using practice::BusinessPracticeSystem.Shared.Database;
using Microsoft.Data.Sqlite;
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
            BusinessPracticeFixture.Require(connection.Number(null, "SELECT MAX(Version) FROM SchemaVersion") == 5, "Five schema versions installed");
            connection.Apply(null, "INSERT INTO Scope VALUES('title-01/practice',1,'before','USD','UTC')");
            connection.Apply(null, "INSERT INTO Scope VALUES('title-02/practice',2,'other','USD','UTC')");
            connection.Apply(null, "INSERT INTO Product(ScopeId,ProductId,Sku,Name,Unit,UnitPriceScaled) VALUES('title-01/practice','p','A','A','unit',25000)");

            try
            {
                connection.Apply(null, "INSERT INTO StockBalance(ScopeId,ProductId,QuantityScaled) VALUES('title-02/practice','p',1000)");
                throw new InvalidOperationException("Cross-scope foreign key was accepted.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("PASS cross-scope product cannot be referenced");
            }
        }

        #endregion

        #region Verify money and quantity precision

        BusinessPracticeFixture.Require(1.001m.QuantityScaled(false).Data.Value == 1001, "Thousandth quantities preserved");
        BusinessPracticeFixture.Require(1.001m.QuantityScaled(true).IsValidationError, "Whole units reject fractions");
        BusinessPracticeFixture.Require((-1m).QuantityScaled(false).IsValidationError, "Negative quantity rejected");
        BusinessPracticeFixture.Require(1.005m.MoneyMinor().Data.Value == 101, "Money rounds away from zero");
        BusinessPracticeFixture.Require(decimal.MaxValue.MoneyMinor().IsValidationError, "Money overflow rejected");

        #endregion

        #region Verify retry identity and rollback through the actual operation boundary

        var ledger = new OperationLedger(database);
        var id = Guid.NewGuid().ToString();
        var first = ledger.Write("title-01/practice", id, "Probe", new { Value = 1 }, (connection, transaction) =>
        {
            connection.Apply(transaction, "UPDATE Scope SET Dataset='after' WHERE ScopeId='title-01/practice'");

            return Result<FoundationProbe>.Success(new(7));
        });
        BusinessPracticeFixture.Require(first.IsSuccess, "Operation mutation commits");
        var replay = ledger.Write<FoundationProbe>("title-01/practice", id, "Probe", new { Value = 1 }, (connection, transaction) =>
            throw new InvalidOperationException("Replay executed the mutation twice"));
        BusinessPracticeFixture.Require(replay.IsSuccess && replay.Data.Value == 7, "Replay returns saved result");
        var changed = ledger.Write<FoundationProbe>("title-01/practice", id, "Probe", new { Value = 2 }, (c, t) => Result<FoundationProbe>.Success(new(8)));
        BusinessPracticeFixture.Require(changed.IsInvalidData, "Changed operation payload is rejected");
        database.Checkpoint = point =>
        {
            if (point == "BeforeCommit")
                throw new IOException("Injected dependency failure");
        };
        var failed = ledger.Write("title-01/practice", Guid.NewGuid().ToString(), "Probe", new { Value = 3 }, (c, t) =>
        {
            c.Apply(t, "UPDATE Scope SET Dataset='bad' WHERE ScopeId='title-01/practice'");

            return Result<FoundationProbe>.Success(new(9));
        });
        database.Checkpoint = null;
        using (var connection = database.Open())
        {
            using var command = connection.Command(null, "SELECT Dataset FROM Scope WHERE ScopeId='title-01/practice'");
            BusinessPracticeFixture.Require(failed.IsSystemError && (string)command.ExecuteScalar() == "after", "Failed commit rolls back mutation");
        }

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var beforeCancel = ledger.Write("title-01/practice", Guid.NewGuid().ToString(), "Probe", new { Value = 4 }, (c, t) => Result<FoundationProbe>.Success(new(1)), cancelled.Token);
        BusinessPracticeFixture.Require(beforeCancel.IsBadRequest, "Cancellation before commit is not success");
        var committedId = Guid.NewGuid().ToString();
        database.Checkpoint = point =>
        {
            if (point == "AfterCommit")
                throw new IOException("Injected lost response");
        };
        var uncertain = ledger.Write("title-01/practice", committedId, "Probe", new { Value = 5 }, (c, t) => Result<FoundationProbe>.Success(new(5)));
        database.Checkpoint = null;
        var recovered = ledger.Write("title-01/practice", committedId, "Probe", new { Value = 5 }, (c, t) => Result<FoundationProbe>.Success(new(99)));
        BusinessPracticeFixture.Require(uncertain.IsSystemError && recovered.Data.Value == 5, "Committed response is recovered without repeating mutation");

        #endregion

        #region Verify failed upgrade preserves the prior workspace

        using (var connection = database.Open())
        {
            connection.Apply(null, "DELETE FROM SchemaVersion WHERE Version=5; DROP TABLE SyncConflict; DROP TABLE CatalogRevision; DROP TABLE BranchEvent;");
        }

        database.Checkpoint = point => throw new IOException("Injected upgrade failure");
        BusinessPracticeFixture.Require(schema.Upgrade().IsSystemError, "Failed upgrade is reported");
        database.Checkpoint = null;
        using (var connection = database.Open())
            BusinessPracticeFixture.Require(connection.Number(null, "SELECT MAX(Version) FROM SchemaVersion") == 4, "Failed upgrade preserves prior version");

        BusinessPracticeFixture.Require(schema.Upgrade().IsSuccess, "Upgrade can retry after rollback");

        #endregion
    }
}

internal sealed record FoundationProbe(long Value);
