# Micro-feature architecture

The refactor covers all 13 applications. The source specification is [micro-feature-vertical-slice/SKILL.md](micro-feature-vertical-slice/SKILL.md); the repository instructions are [../rules.md](../rules.md). The machine-readable inventory is [migration-status.json](migration-status.json).

| Application | Feature folders |
| --- | ---: |
| PayrollSystem | 19 |
| InventorySystem | 35 |
| EnrollmentSystem | 40 |
| SchoolLibrarySystem | 38 |
| BakeryInventorySystem | 27 |
| LeaveManagementSystem | 32 |
| HumanResourceManagementSystem | 51 |
| RealEstateManagementSystem | 86 |
| PizzaOrderingSystem | 3 |
| LibraryManagementSystem | 38 |
| BillingSystem | 2 |
| MemberManagementSystem | 5 |
| CafePointOfSaleSystem | 11 |

The folder counts include concrete screen and report-view actions that need no business service. Business actions each have their own sealed request and response records, service, and explicit registration. Multi-action forms use partial entry-point files in the corresponding action folders while retaining one designer and resource file.

## Structure and dependencies

- `Features/<Action>/<Action>Models.cs`: dedicated immutable request and response records.
- `Features/<Action>/<Action>Service.cs`: business validation and database work, returning `Shared.Result<TResponse>`.
- `Features/<Action>/<Action>Registration.cs`: explicit `Add<Action>Feature()` registration.
- Feature form/entry-point files: input capture, result messages, binding, navigation, and report presentation.
- `Shared/`: result contracts, connection factories, domain rules/value objects, focused transaction helpers, and presentation helpers.
- `Shared/AppServices.cs`: the composition root called by `Program.cs`.

Services do not depend on controls, display dialogs, or inject other feature services. Feature DTOs are not reused by other services. Designer-friendly constructors delegate to injected constructors. Data-backed actions receive connection factories or EF6 context factories, which also support the validation adapters.

The applications retain MySQL, Access/OLE DB, SQLite, SQL Server ADO.NET, and the cafe’s EF6 model. No EF Core provider or Code First migration was added. The separate Database First project/scaffolding requirements in the source specification apply if EF Core is introduced later. Crystal rendering continues in the existing .NET Framework 4.8 helper; the 13 applications remain .NET 10 Windows Forms.

## Behavior covered by the refactor

- Member initialization, listing, creation, editing, and deletion are separate slices; the SQLite tests use a temporary database.
- Billing and pizza calculations/payment validation run in services. Billing retains the source’s 0.45% tax and pizza retains 13%. Out-of-range totals return validation results.
- Cafe catalog, cart, payment, account, and sale actions are independent. Cart state is local to its screen, and sale/header/detail writes are transactional.
- Payroll employee/work records and payroll/deduction/numbering writes are atomic. Its existing wage policy is retained, including the source’s treatment of bread vale.
- Both library applications use transactional book-copy, borrower, borrowing, return, and overdue-settlement actions. Photos are staged safely. The overdue fee retains whole-period division; report period filters retain the original policies.
- Leave employee/work/allowance creation is transactional. Applying leave debits the selected employee, rejects reverse dates, and retains the original half-day calculation for valid requests.
- Inventory stock issue and return actions use database prices and transactional stock, history, and numbering writes. Category renaming preserves its sequence. Returns cannot exceed the outstanding stock-out quantity.
- HR’s horizontal BL/DAL classes were replaced by action services. Employee age and payment totals are calculated outside forms; text is parameterized and report data is loaded through slices.
- Enrollment registration saves student, requirements, and numbering together. Enrollment saves the current level, academic-year record, and grades together, using the newly inserted school-year ID. A repeated enrollment in the same academic year returns a duplicate result.
- Bakery product, stock, reversal, user, and report actions use slices with positional OLE DB bindings. Stock and numbering changes commit together. Reversing a receipt cannot make stock negative.
- Real Estate catalog/opening-stock changes, invoices, quick payments/receipts, plot sales, schedules, and installment receipts use services and transactions. Invoice lines and installment schedules are staged in the screen until Save. Receipt amendments rebuild the plot ledger and installment status. Ledger reads compute running balances without rewriting cheque metadata. Company files are staged before registry publication. Trial date checks remain in a dedicated slice.

## Database requirements and preserved limits

Connection settings are in each application’s `Shared/DatabaseConnections.cs`, with the existing cafe EF6 configuration and HR generated dataset settings retained. Real Estate’s selected company determines its connection string; registry file configuration is in `Shared/CompanyFiles.cs`.

The supplied Leave database script has employee and user counters but no `applicationcode` counter. An existing deployment must supply that row with its intended prefix and next number before applying leave. The service returns a clear missing-sequence result rather than inventing production numbering.

Real Estate’s supplied MDB stores ledger and plot amounts as integers. Services validate whole amounts within that range. Some service-call controls refer to columns absent from the supplied MDB. The call services detect the available schema and return an explicit invalid-data result if a missing field is populated; they do not silently discard those details or alter the schema. Use the matching database schema for those optional fields.

Jet/OLE DB uses its supported default transaction isolation. Related writes remain atomic; duplicate key errors become duplicate-record results. Existing report resources and template names are preserved. The installment receipt data uses the template’s actual `Plotdetail` table name.

## Verification

Run the commands in [../README.md](../README.md#architecture-verification). The audit fails on legacy SQL/EF form access, missing immutable feature models, missing explicit registrations, presentation dependencies in services, and cross-feature service imports. The runtime harness additionally checks response ownership, model immutability, constructor boundaries, resources, and startup construction.

Behavior checks cover result states, authentication binding and failure cases, original calculation policies, malformed input, temporary SQLite CRUD, and scripted transaction commit/rollback paths. Real Estate is exercised against a disposable copy of its supplied Jet MDB: catalog creation, item stock, purchase/sale posting, quick receipts/payments, plot schedules, receipt settlement/amendment, overpayment rejection, company publication, and configured trial expiry. Its four populated Crystal reports must export successfully.

The x64 ACE provider is not installed on the validation machine, so Bakery’s native database test reports a skip. Its adapter-based behavior checks still run. External MySQL and SQL Server deployments are not verified end to end. Build checks do not constitute an interactive review of every screen or every report with production data.

Structured build/runtime results are committed in `../migration-logs/`; full logs are generated locally. The local `../migration-backup.zip` retains the original source and is excluded from Git. Temporary database fixtures are removed after validation; the supplied source databases are not modified by these tests.
