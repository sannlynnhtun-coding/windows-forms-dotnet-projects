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
- `TursoDb.BuildConnectionString(...)` handles local/remote settings and missing-token validation. Application adapters supply paths, URLs, tokens, messages, and their existing local mode, pooling, and foreign-key settings. A null remote URL selects local storage; adapters retain their existing whitespace normalization.
- `TursoDb.IsDuplicateKey(...)` checks only primary/unique error codes. `IsDuplicateRecord(...)` also retains the compatibility provider's unique-constraint message fallback. `IsConstraintViolation(...)` preserves the embedded provider's broader constraint-message check.
- `EmbeddedCommands.ReadRows`, `Execute`, `Scalar<T>`, and `CreateCommand` own embedded-provider parameter binding, including null/blob values and the existing five-second timeout. Readers are caller-owned; transactions remain caller-owned.
- `TursoDb.VacuumInto(...)` owns backup SQL literal escaping. Applications retain destination validation, staging, publishing, and cleanup. The default timeout is 120 seconds; Business Practice explicitly retains five seconds.

Application adapters retain environment variable names, local paths, connection settings, authentication messages, workspace validation, and catalogs. Feature services retain SQL, business rules, error mapping, and transaction boundaries. Report schemas, record-number policies, and book-copy synchronization remain with their owning applications. Thin `DevCode` adapters preserve existing callers and delegate infrastructure to the library.

The extraction preserves existing backup behavior. Local checks confirmed that provider 0.8.3 requires a literal `VACUUM INTO` path and treats doubled apostrophes in that path literally, creating a different filename. Backup destinations containing apostrophes remain an existing provider limitation. Hosted connections were checked through configuration only; regression databases and backups are local disposable fixtures.

Use parameters for values, and keep a connection and its transaction alive for the entire workflow. The library never commits a caller's transaction or selects a shared database for different applications.

Run disposable-database regression checks with:

```powershell
dotnet run --project tooling/TursoDatabaseChecks -c Release
python tooling/audit_turso.py
```
