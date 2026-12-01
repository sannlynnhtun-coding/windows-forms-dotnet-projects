#region Verify common methods against a disposable database

var directory = Path.Combine(Path.GetTempPath(), "TursoDatabaseChecks-" + Guid.NewGuid().ToString("N"));

Directory.CreateDirectory(directory);

try
{
    var path = Path.Combine(directory, "checks.db");
    var settings = new Turso.Data.Sqlite.SqliteConnectionStringBuilder
    {
        DataSource = path,
        Pooling = false
    }.ConnectionString;

    using (var connection = TursoDb.CreateConnection(settings))
    {
        if (connection.State != ConnectionState.Closed)
            throw new InvalidOperationException("CreateConnection must leave opening to the caller.");
    }

    using (var connection = TursoDb.OpenConnection(settings))
    {
        connection.Execute("CREATE TABLE Items (Id INTEGER PRIMARY KEY, Name TEXT, Optional TEXT)");

        using (var transaction = connection.BeginTransaction())
        {
            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                "INSERT INTO Items VALUES (@id, @name, @optional)",
                [("id", 1), ("name", "O'Brien; DROP TABLE Items;"), ("optional", null)]));

            var rows = TursoDb.ReadTable(connection, transaction, "SELECT * FROM Items WHERE Id=@id", ("id", 1));

            if (rows.Rows.Count != 1 || (string)rows.Rows[0]["Name"] != "O'Brien; DROP TABLE Items;"
                || rows.Rows[0]["Optional"] is not DBNull)
                throw new InvalidOperationException("Parameters, nulls, and transaction visibility must be preserved.");

            transaction.Rollback();
        }

        var afterRollback = TursoDb.ReadTable(connection, null, "SELECT * FROM Items");

        if (afterRollback.Rows.Count != 0 || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("ReadTable must preserve rollback and connection ownership.");

        using (var transaction = connection.BeginTransaction())
        {
            connection.Execute(TursoDb.CreateCommand(transaction, "INSERT INTO Items(Id) VALUES (@id)", [("id", 2)]));

            transaction.Commit();
        }
    }

    using (var reopened = TursoDb.OpenConnection(settings))
    {
        var rows = TursoDb.ReadTable(reopened, null, "SELECT Id FROM Items");

        if (rows.Rows.Count != 1 || Convert.ToInt64(rows.Rows[0]["Id"]) != 2)
            throw new InvalidOperationException("Committed data must survive reopening.");
    }

    using (var embedded = TursoDb.CreateEmbeddedConnection(settings))
    {
        embedded.Open();

        if (embedded.State != ConnectionState.Open)
            throw new InvalidOperationException("The embedded provider must remain usable.");
    }

    using var cancellation = new CancellationTokenSource();

    cancellation.Cancel();

    var command = TursoDb.CreateCommand(null, "SELECT 1", [], cancellation.Token);

    if (!command.CancellationToken.IsCancellationRequested)
        throw new InvalidOperationException("Commands must retain the supplied cancellation token.");

    Console.WriteLine(
        "PASS: connection ownership, both providers, parameter binding, nulls, rollback, commit, and cancellation propagation.");
}
finally
{
    Directory.Delete(directory, recursive: true);
}

#endregion
