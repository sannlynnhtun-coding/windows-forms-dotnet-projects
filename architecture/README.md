# Complete menu workflow architecture

All 14 applications follow the [global and repository rules](../rules.md). The explicit [workflow ownership map](workflow-ownership.json) records each existing action identifier, service type, contract namespace, screen owner, domain policy, and embedded-resource identity. The generated [architecture inventory](migration-status.json) records the checked rules and any remaining violations.

| Application | Complete workflows | Existing actions |
| --- | ---: | ---: |
| PayrollSystem | 6 | 19 |
| InventorySystem | 12 | 35 |
| EnrollmentSystem | 10 | 40 |
| SchoolLibrarySystem | 11 | 38 |
| BakeryInventorySystem | 7 | 27 |
| LeaveManagementSystem | 10 | 32 |
| HumanResourceManagementSystem | 12 | 51 |
| RealEstateManagementSystem | 27 | 86 |
| PizzaOrderingSystem | 1 | 3 |
| LibraryManagementSystem | 11 | 38 |
| BillingSystem | 1 | 2 |
| MemberManagementSystem | 1 | 5 |
| CafePointOfSaleSystem | 4 | 11 |

## Structure and ownership

- `Features/<Group>/<Workflow>/` owns a complete menu workflow, including its starting screen, related screens, processing, and success/failure handling. Services stay directly in that folder.
- `<Workflow><Action>Service.cs` exposes the existing action identifier as its public method, returning the established `Result<<Action>Response>` contract. Action names are preserved from the existing action registrations and requests.
- `<Workflow>Models.cs` holds the workflow's named immutable action requests, responses, and associated contract records.
- Partial WinForms entry points stay with their owning workflow. Existing CLR form names, event handler names, designer files, and resource identities remain intact. The hosts have no web controllers or Razor layer to introduce.
- Independent category/unit and department/position workflows remain separate while using their existing maintenance shell and designer. Their handlers and selection state live with the corresponding workflow.
- `Shared/<Capability>/` owns genuinely reused lookups, calculations, and their contracts once. Generic report preview forms belong to shared presentation. A menu may open another workflow, and a workflow may consume a declared shared capability.
- Action and screen registrations remain explicit, with the original registration order and lifetimes preserved in `Shared/AppServices.cs`. Applications do not discover workflows through reflection.

## Reusable helpers and domain policy

Each project owns its receiver extensions in `Shared/DevCode.cs`, using `namespace Shared` and `public static class DevCode`. Extensions are grouped by string validation, database commands, form presentation, date calculations, numbering, and company paths as applicable. Existing callers use receiver syntax.

String checks preserve their original semantics: `IsNullOrEmpty()` includes whitespace, while `IsNullOrZeroLength()` keeps password and sequence checks whitespace sensitive. Nullable flow annotations are retained. Database command extensions bind named parameters through Dapper in each application. Grid and input helpers preserve their existing UI behavior.

Payroll calculation, HR payment policy, book-copy rules, borrower photo staging, borrowing due dates, overdue fees, plot-sale policy, and checkout state live with their owning workflow. Shared invoice rules and plot-ledger accounting retain one shared owner because multiple workflows use them. Connection factories, result contracts, composition roots, and the report bridge remain infrastructure. Framework-generated dataset/resource members retain their required contracts.

The runtime validation program is integration tooling for all applications. Its cross-workflow database scenarios use disposable fixtures and resolve declared types through the embedded ownership manifest. Reflection there checks application contracts; it does not dispatch application features. Focused helper regressions cover null/whitespace validation, leap-day birthdays, recursive input clearing, column visibility, and database-null row values.

The original [action-per-folder specification](micro-feature-vertical-slice/SKILL.md) is historical migration material. Current work follows the complete-workflow structure above.

## Behavior covered by the refactor

- Member listing, creation, editing, and deletion belong to the Members workflow, with database initialization owned by shared setup infrastructure; the SQLite tests use a temporary database.
- Billing and pizza calculations/payment validation run in services. Billing retains the source’s 0.45% tax and pizza retains 13%. Out-of-range totals return validation results.
- Cafe catalog, cart, payment, account, and sale actions are independent. Cart state is local to its screen, and sale/header/detail writes are transactional.
- Payroll employee/work records and payroll/deduction/numbering writes are atomic. Its existing wage policy is retained, including the source’s treatment of bread vale.
- Both library applications use transactional book-copy, borrower, borrowing, return, and overdue-settlement actions. Photos are staged safely. The overdue fee retains whole-period division; report period filters retain the original policies.
- Leave employee/work/allowance creation is transactional. Applying leave debits the selected employee, rejects reverse dates, and retains the original half-day calculation for valid requests.
- Inventory stock issue and return actions use database prices and transactional stock, history, and numbering writes. Category renaming preserves its sequence. Returns cannot exceed the outstanding stock-out quantity.
- HR’s horizontal BL/DAL classes were replaced by action services. Employee age and payment totals are calculated outside forms; text is parameterized and report data is loaded through slices.
- Enrollment registration saves student, requirements, and numbering together. Enrollment saves the current level, academic-year record, and grades together, using the newly inserted school-year ID. A repeated enrollment in the same academic year returns a duplicate result.
- Bakery product, stock, reversal, user, and report actions use Dapper with embedded Turso. Stock and numbering changes commit together. Reversing a receipt cannot make stock negative.
- Real Estate catalog/opening-stock changes, invoices, quick payments/receipts, plot sales, schedules, and installment receipts use services and transactions. Invoice lines and installment schedules are staged in the screen until Save. Receipt amendments rebuild the plot ledger and installment status. Ledger reads compute running balances without rewriting cheque metadata. Company files are staged before registry publication. Trial date checks remain in a dedicated slice.

## Database requirements and preserved limits

The required database flow for every Windows Forms application is:

```text
Windows Form -> owning feature service -> application database adapter -> TursoDatabase class library -> Turso
```

The existing shared owners are `Shared/DatabaseConnections.cs` in Payroll, Inventory, Enrollment, School Library, Bakery Inventory, Leave, Human Resources, Real Estate, Library Management, and Cafe Point of Sale; `Shared/MemberDatabase.cs` in Member Management; `Shared/BillingPriceCatalog.cs` in Billing; `Shared/PizzaMenuCatalog.cs` in Pizza Ordering; and `Shared/Database/PracticeDatabase.cs` in Business Practice. Feature services own workflow SQL and transaction boundaries, while shared owners manage provider construction and connection configuration. Forms call services for results and handle presentation. Applications retain independent databases.

All 14 applications reference the common [TursoDatabase class library](../shared/TursoDatabase/README.md) for provider construction. Their existing `Sql` and `ReadTable` helpers delegate common parameter binding and table loading to the library. Each application owns its connection configuration or database catalog. Real Estate resolves the selected company to its own database file. The registry path is owned by `Shared/CompanyFiles.cs`. Human Resources retains the typed report tables.

Common connection-string assembly, token validation, duplicate/constraint classification, embedded command binding, and backup SQL also live in the library. `python tooling/audit_turso.py` verifies library references and use across all applications and rejects copied provider construction, parameter-binding implementations, error-code checks, and direct database package versions. Application-specific database policy remains with its existing owner.

The supplied Leave database script has employee and user counters but no `applicationcode` counter. An existing deployment must supply that row with its intended prefix and next number before applying leave. The service returns a clear missing-sequence result rather than inventing production numbering.

Real Estate’s supplied MDB stores ledger and plot amounts as integers. Services validate whole amounts within that range. Some service-call controls refer to columns absent from the supplied MDB. The call services detect the available schema and return an explicit invalid-data result if a missing field is populated; they do not silently discard those details or alter the schema. Use the matching database schema for those optional fields.

Turso transactions keep related writes atomic. Duplicate key errors become duplicate-record results. Existing report resources and template names are preserved. The installment receipt data uses the template’s actual `Plotdetail` table name.

## Verification

Run the commands in [../README.md](../README.md#architecture-verification). The static audit checks flat workflow folders, service and action names, consolidated immutable models, explicit registrations, generic receiver helpers, policy ownership, preserved embedded-resource identities, presentation dependencies, cross-workflow service imports, and detected legacy SQL/EF form access. Its scope is recorded in the inventory; a passing static audit does not establish interactive behavior. The runtime harness checks action/request naming, service boundaries, model ownership, resources, startup construction, and receiver-helper behavior. It reads the ownership manifest only inside the validation tool; application dispatch remains explicitly registered.

Behavior checks cover result states, authentication binding and failure cases, original calculation policies, malformed input, temporary SQLite CRUD, and scripted transaction commit/rollback paths. Real Estate is exercised against a disposable embedded Turso database: catalog creation, item stock, purchase/sale posting, quick receipts/payments, plot schedules, receipt settlement/amendment, overpayment rejection, company publication, and configured trial expiry. Its four populated Crystal reports must export successfully.

Bakery and Real Estate can also run their feature checks against disposable copies of converted Access data. Hosted deployments and production report contents are outside the runtime suite.

Structured build/runtime results are committed in `../migration-logs/`; full logs are generated locally. The local `../migration-backup.zip` retains the original source and is excluded from Git. Temporary database fixtures are removed after validation; the supplied source databases are not modified by these tests.
