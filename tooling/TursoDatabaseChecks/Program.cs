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

    #region Verify local and remote settings without connecting to a hosted database

    var localSettings = new Turso.Data.Sqlite.SqliteConnectionStringBuilder(
        TursoDb.BuildConnectionString(
            path,
            null,
            null,
            "Missing test token.",
            localMode: Turso.Data.Sqlite.SqliteOpenMode.ReadWrite,
            pooling: false,
            foreignKeys: true));

    if (localSettings.DataSource != path || localSettings.Mode != Turso.Data.Sqlite.SqliteOpenMode.ReadWrite
        || localSettings.Pooling
        || localSettings.ForeignKeys != true)
        throw new InvalidOperationException("Local file open mode and connection flags must be preserved.");

    var remoteSettings = new Turso.Data.Sqlite.SqliteConnectionStringBuilder(
        TursoDb.BuildConnectionString(
            path,
            "libsql://example.invalid",
            "test-token",
            "Missing test token.",
            localMode: Turso.Data.Sqlite.SqliteOpenMode.ReadWrite,
            foreignKeys: true));

    if (remoteSettings.DataSource != "libsql://example.invalid" || remoteSettings.ForeignKeys != true
        || remoteSettings.Mode != Turso.Data.Sqlite.SqliteOpenMode.ReadWriteCreate
        || (string)remoteSettings["Auth Token"] != "test-token")
        throw new InvalidOperationException("Remote settings must retain the token and the provider's default mode.");

    foreach (var token in new string?[] { null, "", "  " })
    {
        try
        {
            TursoDb.BuildConnectionString(path, "libsql://example.invalid", token, "Missing test token.");

            throw new InvalidOperationException("A remote connection must reject a missing authentication token.");
        }
        catch (InvalidOperationException ex) when (ex.Message == "Missing test token.")
        {
        }
    }

    #endregion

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

        #region Verify unique constraint classification using the real provider

        try
        {
            connection.Execute("INSERT INTO Items(Id) VALUES (2)");

            throw new InvalidOperationException("The duplicate primary key must fail.");
        }
        catch (Turso.Data.Sqlite.SqliteException ex)
        {
            if (!TursoDb.IsDuplicateRecord(ex)
                || TursoDb.IsDuplicateKey(ex) != (ex.SqliteExtendedErrorCode is 1555 or 2067))
                throw new InvalidOperationException(
                    "Duplicate classification must retain code-only and fallback behavior.");
        }

        connection.Execute("CREATE TABLE CheckedValues (Value INTEGER CHECK (Value > 0))");

        try
        {
            connection.Execute("INSERT INTO CheckedValues VALUES (-1)");

            throw new InvalidOperationException("The check constraint must fail.");
        }
        catch (Turso.Data.Sqlite.SqliteException ex)
        {
            if (TursoDb.IsDuplicateRecord(ex) || TursoDb.IsDuplicateKey(ex))
                throw new InvalidOperationException("A non-unique constraint must not be classified as a duplicate.");
        }

        #endregion
    }

    using (var reopened = TursoDb.OpenConnection(settings))
    {
        var rows = TursoDb.ReadTable(reopened, null, "SELECT Id FROM Items");

        if (rows.Rows.Count != 1 || Convert.ToInt64(rows.Rows[0]["Id"]) != 2)
            throw new InvalidOperationException("Committed data must survive reopening.");

        var backupPath = Path.Combine(directory, "backup.db");

        TursoDb.VacuumInto(reopened, backupPath);

        reopened.Close();

        using var backup = TursoDb.OpenConnection("Data Source=" + backupPath + ";Pooling=False");

        if (backup.ExecuteScalar<long>("SELECT Id FROM Items") != 2)
            throw new InvalidOperationException("The backup must preserve committed data.");
    }

    using (var embedded = TursoDb.CreateEmbeddedConnection(settings))
    {
        embedded.Open();

        if (embedded.State != ConnectionState.Open)
            throw new InvalidOperationException("The embedded provider must remain usable.");
    }

    #region Exercise embedded commands with their original binding and timeout

    var embeddedPath = Path.Combine(directory, "embedded.db");

    using (var embedded = TursoDb.CreateEmbeddedConnection("Data Source=" + embeddedPath + ";Pooling=False"))
    {
        embedded.Open();

        EmbeddedCommands.Execute(embedded, null, "CREATE TABLE Items (Id INTEGER PRIMARY KEY, Name TEXT, Data BLOB)");

        using (var transaction = embedded.BeginTransaction())
        {
            var affected = EmbeddedCommands.Execute(
                embedded,
                transaction,
                "INSERT INTO Items VALUES (@id, @name, @data)",
                ("@id", 1L),
                ("@name", null),
                ("@data", new byte[] { 1, 2 }));
            var count = EmbeddedCommands.Scalar<long>(embedded, transaction, "SELECT COUNT(*) FROM Items");

            using (var reader = EmbeddedCommands.ReadRows(embedded, transaction, "SELECT Name, Data FROM Items"))
            {
                if (affected != 1 || count != 1 || !reader.Read() || !reader.IsDBNull(0)
                    || reader.GetValue(1) is not byte[] bytes
                    || bytes.Length != 2)
                    throw new InvalidOperationException(
                        "Embedded commands must preserve untyped null and blob binding.");
            }

            transaction.Rollback();
        }

        if (EmbeddedCommands.Scalar<long>(embedded, null, "SELECT COUNT(*) FROM Items") != 0)
            throw new InvalidOperationException("Embedded commands must honor the caller's rollback.");

        var commandSettings = EmbeddedCommands.CreateCommand(null, "SELECT @text", [("@text", "hello")]);

        if (commandSettings.CommandTimeout != 5
            || EmbeddedCommands.Scalar<string>(embedded, null, "SELECT @text", ("@text", "hello")) != "hello")
            throw new InvalidOperationException(
                "Embedded scalar conversion and the five-second timeout must be preserved.");

        var embeddedBackup = Path.Combine(directory, "embedded-backup.db");

        TursoDb.VacuumInto(embedded, embeddedBackup, commandTimeout: 5);

        if (!File.Exists(embeddedBackup))
            throw new InvalidOperationException("The embedded provider must support the common backup method.");

        try
        {
            EmbeddedCommands.Execute(embedded, null, "INSERT INTO Items(Id) VALUES (1),(1)");

            throw new InvalidOperationException("The embedded duplicate key must fail.");
        }
        catch (global::Turso.Raw.Public.TursoException ex)
        {
            if (!TursoDb.IsConstraintViolation(ex))
                throw new InvalidOperationException(
                    "Embedded constraint classification must retain its original behavior.");
        }
    }

    #endregion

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
