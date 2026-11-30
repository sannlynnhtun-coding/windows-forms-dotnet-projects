# Windows Forms projects — .NET 10

All 13 applications now target `net10.0-windows` with SDK-style project files. Project files, project directories, solutions, assembly names, and application namespaces use the names below.

Open [WindowsFormsSystem.slnx](WindowsFormsSystem.slnx) to work with all applications, or open an application's individual solution.

| Application | Individual solution |
| --- | --- |
| PayrollSystem | [PayrollSystem.slnx](PayrollSystem/PayrollSystem.slnx) |
| InventorySystem | [InventorySystem.slnx](InventorySystem/InventorySystem.slnx) |
| EnrollmentSystem | [EnrollmentSystem.slnx](EnrollmentSystem/EnrollmentSystem.slnx) |
| SchoolLibrarySystem | [SchoolLibrarySystem.slnx](SchoolLibrarySystem/SchoolLibrarySystem.slnx) |
| BakeryInventorySystem | [BakeryInventorySystem.slnx](BakeryInventorySystem/BakeryInventorySystem.slnx) |
| LeaveManagementSystem | [LeaveManagementSystem.slnx](LeaveManagementSystem/LeaveManagementSystem.slnx) |
| HumanResourceManagementSystem | [HumanResourceManagementSystem.slnx](HumanResourceManagementSystem/HumanResourceManagementSystem.slnx) |
| RealEstateManagementSystem | [RealEstateManagementSystem.slnx](RealEstateManagementSystem/RealEstateManagementSystem.slnx) |
| PizzaOrderingSystem | [PizzaOrderingSystem.slnx](PizzaOrderingSystem/PizzaOrderingSystem.slnx) |
| LibraryManagementSystem | [LibraryManagementSystem.slnx](LibraryManagementSystem/LibraryManagementSystem.slnx) |
| BillingSystem | [BillingSystem.slnx](BillingSystem/BillingSystem.slnx) |
| MemberManagementSystem | [MemberManagementSystem.slnx](MemberManagementSystem/MemberManagementSystem.slnx) |
| CafePointOfSaleSystem | [CafePointOfSaleSystem.slnx](CafePointOfSaleSystem/CafePointOfSaleSystem.slnx) |

## Architecture

The global complete-workflow rules apply to existing code in all 13 applications and to future changes. Read [rules.md](rules.md) and the [architecture guide](architecture/README.md). The original action-per-folder specification is preserved as historical material at [SKILL.md](architecture/micro-feature-vertical-slice/SKILL.md).

Business actions live directly under `Features/<Group>/<Workflow>/` as `<Workflow><Action>Service.cs`, with immutable contracts in `<Workflow>Models.cs`, explicit action registrations, and thin WinForms entry points. Shared capabilities have one owner under `Shared/`. `Shared/AppServices.cs` composes each application. Form resources and designer layouts retain their original identities.

All 13 applications pass the [architecture inventory](architecture/migration-status.json): no SQL or EF access remains in form handlers, and no legacy horizontal business/data layers remain in use. Existing ADO.NET and EF6 providers are retained; EF Core has not been introduced.

## Build and run

Install a .NET 10 SDK. `global.json` selects an installed .NET 10 feature band. A Visual Studio installation with .NET 10 Windows Forms support can open the solutions and designers.

```powershell
dotnet build WindowsFormsSystem.slnx -c Release
dotnet run --project PayrollSystem/PayrollSystem/PayrollSystem.csproj -c Release --no-build
```

Set the desired application as the startup project in Visual Studio. Outputs are under each project's `bin/Release/net10.0-windows` directory. RealEstateManagementSystem adds a `win-x86` subdirectory and requires the x86 .NET 10 Desktop Runtime because its existing database uses Microsoft Jet OLE DB.

To publish an application:

```powershell
dotnet publish PayrollSystem/PayrollSystem/PayrollSystem.csproj -c Release -o artifacts/publish/PayrollSystem
```

The report viewer and report templates are included in build and publish outputs.

## Reporting compatibility

The 13 application projects run on .NET 10. Crystal Reports still uses .NET Framework: SAP's supported-platform documentation lists .NET Framework 4.8 for its Visual Studio runtime ([SAP supported platforms](https://assets.cdn.sap.com/sapcom/docs/2016/06/f871031e-757c-0010-82c7-eda71af511fa.pdf)).

To preserve existing `.rpt` layouts, the eight applications that use Crystal Reports open reports in a separate viewer window through `compatibility/LegacyReportSystem`. This additional helper targets .NET Framework 4.8, runs as x64, and requires the SAP Crystal Reports 13.0.33 64-bit runtime. Those prerequisites are installed on the migration machine. The helper receives a snapshot of the report data through temporary XML files and removes those files after the viewer closes. Crystal assemblies are not referenced by the .NET 10 applications.

HumanResourceManagementSystem uses ReportViewerCore.WinForms for its existing RDLC reports. Its existing analog clock control is retained and passed a construction check on .NET 10.

## Databases

Most applications still use their original database technologies, schemas, and connection settings. Queries now belong to feature services, use parameters, and use transactions for related writes. Configure the corresponding database services before using database features:

- Payroll and enrollment use the MySQL connection factories in each application’s `Shared/DatabaseConnections.cs`. The old `sslMode=none` spelling was changed to `sslMode=Disabled` for the updated connector.
- Payroll uses Dapper with Turso. See [Payroll database setup](PayrollSystem/README.md) to import an existing MySQL database.
- Library Management uses Dapper with Turso. See [Library Management database setup](LibraryManagementSystem/README.md) to import an existing MySQL database.
- School Library uses Dapper with Turso. See [School Library database setup](SchoolLibrarySystem/README.md) to import an existing MySQL database.
- Inventory uses Dapper with Turso. See [Inventory database setup](InventorySystem/README.md) to import an existing MySQL database.
- Leave Management uses Dapper with Turso. See [Leave Management database setup](LeaveManagementSystem/README.md) to import an existing MySQL database.
- Bakery inventory uses its supplied Access database and requires a compatible Microsoft ACE OLE DB provider.
- Real estate uses its supplied Access database with the 32-bit Microsoft Jet provider.
- Human resources uses Microsoft.Data.SqlClient with the SQL Server settings in `Shared/DatabaseConnections.cs` and the generated dataset settings.
- Cafe point of sale uses SQL Server LocalDB and the supplied MDF through its preserved Entity Framework model and the Microsoft.Data.SqlClient-based EF6 provider. Its SQL provider is registered at startup, and model metadata is embedded in the assembly. Provider configuration follows [Microsoft's EF6 migration guidance](https://learn.microsoft.com/en-us/ef/ef6/what-is-new/microsoft-ef6-sqlserver). The original EDMX retains its design-time provider; the embedded runtime SSDL uses the modern provider.
- Member management uses Dapper and Turso with its existing SQLite file by default. See [Member Management database configuration](MemberManagementSystem/README.md) for hosted Turso setup.

Existing database, image, and report assets that previously lived only under `bin/Debug` have been copied into source directories and configured for deployment. The original build folders remain available.

The existing SQL Server connection strings explicitly use `Encrypt=Optional` to preserve their previous connection policy after the driver migration. Database server names and credentials are unchanged.

## Architecture verification

```powershell
python tooling/audit_architecture.py
python -m unittest discover -s tooling -p test_architecture_audit.py
dotnet run --project tooling/CodeFormattingSystem -- .
dotnet build WindowsFormsSystem.slnx -c Debug -warnaserror
dotnet build WindowsFormsSystem.slnx -c Release -warnaserror
dotnet build tooling/MigrationValidationSystem -c Release -warnaserror
python validate_runtime.py
python build_all.py --solutions --rebuild
```

The 387 existing actions are owned by 113 complete menu workflows under `Features/<Group>/<Workflow>/`, with shared capabilities under one shared owner. See the [ownership map](architecture/workflow-ownership.json) and [architecture guide](architecture/README.md). Receiver helpers live in each owning project’s `Shared/DevCode.cs`.

The feature checks verify result statuses, immutable feature models, service boundaries, authentication parameter binding and failures, calculations, and transaction behavior. SQLite member CRUD and Real Estate accounting workflows run against disposable databases. Four populated Real Estate Crystal reports are exported to verify their data bindings, including the receipt template’s `Plotdetail` table name.

Bakery’s native Access check is skipped on this machine because a compatible x64 ACE provider is not installed. Its contract, calculation, positional-parameter, and transaction tests pass using the test adapter. MySQL and SQL Server workflows use connection adapters in the tests; their production servers are not exercised end to end. See the [architecture guide](architecture/README.md) for preserved policies and database requirements.

## Validation

- The combined Debug and Release solutions build with zero warnings and zero errors.
- All 13 individual Release solutions pass full rebuilds with warnings treated as errors.
- Resource-loading, startup-form construction, and database-connection configuration checks pass for all 13 applications.
- Additional human-resources main-menu and report-form construction checks pass.
- All three typed datasets pass populated XML round-trip and typed-clone checks after obsolete formatter constructors were removed.
- Human-resources table adapters use the modern SQL provider and retain their configured connection strings.
- The cafe's embedded EF6 model generates SQL with the modern provider without connecting to a database.
- All 74 Crystal report templates load successfully using the installed Crystal runtime.
- A payroll publish check confirms that its report helper and report templates are deployed, including with `--no-build`.

These checks do not verify every database operation, report populated with live data, or interactive workflow. Warning fixes include updated SQL providers, removal of obsolete formatter constructors and unused declarations, complete image-file reads, and using the actual open Purchase form instead of an uninitialized field.

Full build and runtime logs are generated locally in `migration-logs`; the repository includes the structured validation summaries. `migration-projects.json` records each project's current path. `build_all.py` builds application projects sequentially; `validate_runtime.py` uses the validation tool under `tooling/MigrationValidationSystem`.

The local `migration-backup.zip` preserves the original source, and `sourcecodester-downloads` retains the downloaded archives. These migration inputs, build outputs, and caches are excluded from Git. The source assets needed by the applications are included.
