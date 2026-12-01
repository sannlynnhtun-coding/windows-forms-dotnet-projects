# Shared Turso database library

All 14 Windows Forms applications reference `TursoDatabase.csproj`. This .NET 10 class library owns the Turso and Dapper package references and common connection, command, and table-reading methods. It has no Windows Forms dependency or application-specific configuration.

```text
Form -> feature service -> application database adapter -> TursoDatabase -> Turso
```

- `TursoDb.CreateConnection(connectionString)` returns a closed compatibility-provider connection. The caller opens and disposes it.
- `TursoDb.OpenConnection(connectionString)` opens that connection and disposes it if opening fails. The caller disposes the returned connection.
- `TursoDb.CreateEmbeddedConnection(connectionString)` preserves Business Practice's embedded provider and returns a closed connection.
- `TursoDb.CreateCommand(transaction, text, parameters, cancellationToken)` binds named values with Dapper and retains the caller's transaction and cancellation token.
- `TursoDb.ReadTable(connection, transaction, text, parameters)` reads a table and disposes its reader. It leaves the supplied connection and transaction under caller ownership.

Application adapters retain environment variable names, authentication checks, local paths, connection settings, workspace validation, and catalogs. Feature services retain SQL, business rules, error mapping, and transaction boundaries. Report conversions remain in their owning applications. Business Practice retains its provider-specific parameter binding and command timeout.

Use parameters for values, and keep a connection and its transaction alive for the entire workflow. The library never commits a caller's transaction or selects a shared database for different applications.

Run disposable-database regression checks with:

```powershell
dotnet run --project tooling/TursoDatabaseChecks -c Release
```
