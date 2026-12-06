# Windows Forms projects — .NET 10

All 14 applications now target `net10.0-windows` with SDK-style project files. Project files, project directories, solutions, assembly names, and application namespaces use the names below.

Open [WindowsFormsSystem.slnx](WindowsFormsSystem.slnx) to work with all applications, or open an application's individual solution.

Each of the 100 practice apps has its own `.slnx` next to its PRD. For example, open [03-RestaurantPos.slnx](practice-apps/03-RestaurantPos/03-RestaurantPos.slnx) to work on Bistro POS. The shared library, report viewer, and tooling projects also have a `.slnx` in their respective project folders.

Each WinForms project has a README with its overview, workflow locations, and sign-in instructions. In Solution Explorer, look under **Features → Login** for sign-in and **Features → Home** for the startup dashboard or main workspace.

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
| BusinessPracticeSystem | [BusinessPracticeSystem.slnx](BusinessPracticeSystem/BusinessPracticeSystem.slnx) |

## Imported projects

| Project | Individual solution | Storage |
| --- | --- | --- |
| Fitness Tracking System | [FitnessTrackingSystem.slnx](FitnessTrackingSystem/FitnessTrackingSystem.slnx) | Local SQLite through the shared Turso library, with optional MySQL |
| Dashboard Page Using HTML Sample | [DashboardPageUsingHtmlSample.slnx](DashboardPageUsingHtmlSample/DashboardPageUsingHtmlSample.slnx) | In-memory POS demo data |

Both projects target .NET 10 and are included in [WindowsFormsSystem.slnx](WindowsFormsSystem.slnx).

## Architecture

The global complete-workflow rules apply to existing code in all 14 applications and to future changes. Read [rules.md](rules.md) and the [architecture guide](architecture/README.md). The original action-per-folder specification is preserved as historical material at [SKILL.md](architecture/micro-feature-vertical-slice/SKILL.md).

Business actions live directly under `Features/<Group>/<Workflow>/` as `<Workflow><Action>Service.cs`, with immutable contracts in `<Workflow>Models.cs`, explicit action registrations, and thin WinForms entry points. Shared capabilities have one owner under `Shared/`. `Shared/AppServices.cs` composes each application. Form resources and designer layouts retain their original identities.

All 14 applications pass the [architecture inventory](architecture/migration-status.json): no SQL or EF access remains in form handlers, and no legacy horizontal business/data layers remain in use. Each application owns its Turso database configuration and uses Dapper for data access.

## Build and run

Install a .NET 10 SDK. `global.json` selects an installed .NET 10 feature band. A Visual Studio installation with .NET 10 Windows Forms support can open the solutions and designers.

```powershell
dotnet build WindowsFormsSystem.slnx -c Release
dotnet run --project PayrollSystem/PayrollSystem/PayrollSystem.csproj -c Release --no-build
```

Set the desired application as the startup project in Visual Studio. Outputs are under each project's `bin/Release/net10.0-windows` directory. RealEstateManagementSystem adds a `win-x64` subdirectory and uses the x64 .NET 10 Desktop Runtime.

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

All applications reference the shared [TursoDatabase class library](shared/TursoDatabase/README.md) for connection creation and common database methods. Application adapters keep their existing configuration, while feature services retain business SQL and transactions.

All 14 applications use their own Turso databases with Dapper. The setup guides describe how to open an embedded database or configure hosted Turso where supported.

- Enrollment uses Dapper with Turso. See [Enrollment database setup](EnrollmentSystem/README.md) to import an existing MySQL database.
- Billing and Pizza Ordering seed their original prices into independent catalogs. See [Billing setup](BillingSystem/README.md) and [Pizza Ordering setup](PizzaOrderingSystem/README.md).
- Business Practice uses an embedded database for each workspace. See [Business Practice setup](BusinessPracticeSystem/README.md).
- Payroll uses Dapper with Turso. See [Payroll database setup](PayrollSystem/README.md) to import an existing MySQL database.
- Library Management uses Dapper with Turso. See [Library Management database setup](LibraryManagementSystem/README.md) to import an existing MySQL database.
- School Library uses Dapper with Turso. See [School Library database setup](SchoolLibrarySystem/README.md) to import an existing MySQL database.
- Inventory uses Dapper with Turso. See [Inventory database setup](InventorySystem/README.md) to import an existing MySQL database.
- Leave Management uses Dapper with Turso. See [Leave Management database setup](LeaveManagementSystem/README.md) to import an existing MySQL database.
- Bakery Inventory uses Dapper with Turso. See [Bakery Inventory database setup](BakeryInventorySystem/README.md) to convert an existing Access database.
- Real Estate uses Dapper with embedded Turso. See [Real Estate database setup](RealEstateManagementSystem/README.md) to convert its Access registry and company databases.
- Human Resources uses Dapper with Turso. See [Human Resources database setup](HumanResourceManagementSystem/README.md) to migrate an existing SQL Server database.
- Cafe Point of Sale uses Dapper with Turso. See [Cafe Point of Sale database setup](CafePointOfSaleSystem/README.md) to migrate SQL Server LocalDB data.
- Member management uses Dapper and Turso with its existing SQLite file by default. See [Member Management database configuration](MemberManagementSystem/README.md) for hosted Turso setup.

Existing database, image, and report assets that previously lived only under `bin/Debug` have been copied into source directories and configured for deployment. The original build folders remain available.


## Architecture verification

```powershell
python tooling/audit_architecture.py
python tooling/audit_turso.py
python -m unittest discover -s tooling -p test_architecture_audit.py
dotnet run --project tooling/CodeFormattingSystem -- .
dotnet build WindowsFormsSystem.slnx -c Debug -warnaserror
dotnet build WindowsFormsSystem.slnx -c Release -warnaserror
dotnet build tooling/MigrationValidationSystem -c Release -warnaserror
python validate_runtime.py
python build_all.py --solutions --rebuild
```

Application actions are owned by complete menu workflows under `Features/<Group>/<Workflow>/`, with shared capabilities under one shared owner. See the [ownership map](architecture/workflow-ownership.json) and [architecture guide](architecture/README.md). Receiver helpers live in each owning project’s `Shared/DevCode.cs`.

The feature checks verify result statuses, immutable feature models, service boundaries, authentication parameter binding and failures, calculations, and transaction behavior. SQLite member CRUD and Real Estate accounting workflows run against disposable databases. Four populated Real Estate Crystal reports are exported to verify their data bindings, including the receipt template’s `Plotdetail` table name.

Bakery Inventory feature checks use embedded Turso for stock transactions and report queries. See the [architecture guide](architecture/README.md) for preserved policies and database requirements.

## Validation

- The combined Debug and Release solutions build with zero warnings and zero errors.
- All 14 individual Release solutions pass full rebuilds with warnings treated as errors.
- Resource-loading, startup-form construction, and database-connection configuration checks pass for all 14 applications.
- Additional human-resources main-menu and report-form construction checks pass.
- All three typed datasets pass populated XML round-trip and typed-clone checks after obsolete formatter constructors were removed.
- All 74 Crystal report templates load successfully using the installed Crystal runtime.
- A payroll publish check confirms that its report helper and report templates are deployed, including with `--no-build`.

These checks do not verify every database operation, report populated with live data, or interactive workflow. Warning fixes include updated SQL providers, removal of obsolete formatter constructors and unused declarations, complete image-file reads, and using the actual open Purchase form instead of an uninitialized field.

Full build and runtime logs are generated locally in `migration-logs`; the repository includes the structured validation summaries. `migration-projects.json` records each project's current path. `build_all.py` builds application projects sequentially; `validate_runtime.py` uses the validation tool under `tooling/MigrationValidationSystem`.

The local `migration-backup.zip` preserves the original source, and `sourcecodester-downloads` retains the downloaded archives. These migration inputs, build outputs, and caches are excluded from Git. The source assets needed by the applications are included.
