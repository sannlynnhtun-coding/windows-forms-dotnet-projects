# Research: 100-App Collection, Business First

**Date**: 2026-11-23. Research is source/schema inspection and official-document verification, not new application runtime validation.

## R01 — Hosts and legacy reuse

**Decision**: Deliver one explicitly composed category host per category. M1 is BusinessPracticeSystem, with 20 separately discoverable title entry workflows. Retain all 13 original applications and treat the original reuse register as candidates whose suitability must be proved. Prefer direct reuse when complete; use a new independent store when missing capabilities would require modifying an existing schema. Do not connect new transactions to legacy databases.

**Rationale**: FR-008 allows multiple titles per executable. A category shell avoids 100 duplicate startup projects while retaining independently owned workflows. Inspection found Cafe transactions store no price/quantity snapshots, Inventory has no serial/bin/threshold fields, and Bakery has no durable client operation identity for retry-safe sales. These are concrete schema limitations, not naming concerns. M1 therefore needs a complete new store even for those mapped titles. Bakery's historical stock-out totals can still support a schema-preserving read-only daily summary as separate reuse work, not a substitute for a reliable sale ledger.

**Alternatives considered**: 100 new executables (unnecessary duplication); changing original schemas (violates preserved-schema default); dual-writing legacy and companion databases (no single transaction); invoking existing action services from new services (forbidden); recomputing historical cafe revenue from current product prices (incorrect).

**Local evidence**: Cafe Model1.edmx and Features/Sales/Checkout/CheckoutModels.cs; Bakery Features/Stock/StockIssues/StockIssuesIssueStockService.cs and Features/Reports/InventoryReports/InventoryReportsGetStockIssueReportService.cs; Inventory db_inventory.sql and Features/Catalog/Items/ItemsModels.cs. All paths are relative to each application's inner project directory. The Bakery legacy report recalculates from current prices: preserve it, and query stored OUTTOTPRICE only in a new summary workflow.

## R02 — New persistence and threading

**Decision**: New record-oriented category hosts use direct Microsoft.Data.Sqlite ADO.NET, parameterized SQL, explicit reviewed schema scripts, foreign keys, WAL, and transaction-per-write. No EF Core or EF migrations. Keep synchronous public Result<T> action methods and execute long database/file operations from a presentation-owned Task.Run with captured immutable inputs, a cancellation token, and connection creation inside the worker. Return and bind on the UI thread; use InvokeAsync only for progress callbacks. Never share controls or a live connection with a worker.

**Rationale**: SQLite supports local disposable fixtures without a server, while original providers remain unchanged. Its async methods execute synchronously; transaction locking must be bounded. Existing audit and runtime rules recognize synchronous Result<T> service methods. This avoids silently weakening those checks. Connection lifecycle and transaction cancellation remain service responsibilities.

**Alternatives considered**: New SQL Server/MySQL dependency (unnecessary for local practice); generic repositories shared across features (unnecessary indirection); Task<Result<T>> everywhere (requires coordinated changes to both audit and harness); JSON files for multi-table stock/sale writes (no database transaction).

**Sources**: [SQLite async limitations](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/async), [transactions](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/transactions), [database errors](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/database-errors), [WinForms thread-safe calls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls). Checked 2026-11-23. Use separate connections per operation; one writer can cause contention, which must become a bounded retryable failure.

## R03 — Dependencies and document output

**Decision**: M1 uses .NET 10 Windows Forms, the SDK selected by global.json (installed 10.0.404), existing Microsoft.Extensions.DependencyInjection 10.0.15 convention, Microsoft.Data.Sqlite 10.0.0 as the initial explicit restore baseline, and PDFsharp-GDI 6.2.0 for real PDF output. Enable package lock files for new projects. Restore/build and dependency-audit results must be captured before accepting these package pins; do not conceal warnings or silently float versions. Any required supported patch update is recorded in the dependency lock and evidence.

**Rationale**: No paid service is needed; PDF export must create real documents rather than depend on an interactive printer dialog. The selected PDFsharp release is MIT-licensed. Current PDFsharp 6.5+ has different licensing, so an unbounded latest-version selection is unsuitable. Existing packages and project files are not upgraded as planning work.

**Alternatives considered**: Print-to-PDF only (not repeatable programmatic output); current PDFsharp without checking license; adding a commercial report platform to new hosts. Existing Crystal/RDLC integrations remain untouched.

**Sources**: [Microsoft.Data.Sqlite 10.0.0](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.0), [PDFsharp-GDI 6.2.0](https://www.nuget.org/packages/PDFsharp-GDI/6.2.0), [6.2.0 license](https://github.com/empira/PDFsharp/blob/v6.2.0/LICENSE), [current license boundaries](https://docs.pdfsharp.net/General/License/License.html). Checked 2026-11-23. Include the selected release's notices in published output.

## R04 — Reuse and rollout integration

**Decision**: Register new applications explicitly in build inventory, ownership inventory and combined/individual solutions. Extend runtime inventory with optional startupForm, targetFramework, runtimeIdentifier and validationProfile fields while leaving legacy defaults intact. Rebuild the harness after ownership changes. Extend audit coverage to detect an unregistered application or unregistered action service. New profiles do not claim typed-dataset or legacy database checks that do not apply.

**Rationale**: build_all.py consumes migration-projects.json; validate_runtime.py infers root-namespace startup forms from Application.Run and has a RealEstate x86 special case. WorkflowOwnership embeds inventory at build time. audit_architecture.py only checks registered applications and writes migration-status.json. Simply appending new projects would yield failures or omissions.

**Alternatives considered**: A second competing app inventory; reflection-based production discovery; treating legacy migration status as title acceptance. Existing harness reflection is test infrastructure, not application dispatch.

## R05 — Shared owners and external exchanges

**Decision**: BusinessPracticeSystem has explicit Shared/Catalog, Shared/Stock, Shared/Money, Shared/Documents, Shared/PracticeData and Shared/Database capabilities. Their capability contracts are independent of title DTOs. Feature services may invoke these capabilities, never other feature action services. A transactional shared capability receives the current connection/transaction, never starts a second commit. M1 title 17 uses a versioned local order file; title 20 exchanges append-only branch events and versioned catalog edits using real local files. Define both in contracts/business-exchange.md.

**Rationale**: Most business titles share stock/receipt calculations but have different policies: expiry, serial identity, garment variants, weight, compatibility, table ordering, or branch conflicts. Keep those policies in the title owner. Do not create a generic configurable CRUD application in place of complete workflows.

**Alternatives considered**: One shared Sales feature for all titles; duplicate stock and currency code per title; cloud sync and payment gateways; automatic stock conflict resolution. These either obscure ownership or exceed practice scope.

## R06 — Acceptance and remaining categories

**Decision**: M1 is the executable implementation increment. Later categories retain their complete matrix requirements, fixed host map, order, and risk gates in collection-roadmap.md. Before each later milestone's tasks are generated, append its domain-specific design and dependency verification to these artifacts, preserving the approved product scope; do not invent medical or financial rules. This is staged technical design, not an unresolved M1 dependency.

**Rationale**: The collection has fundamentally different tools and games; front-loading unused dependencies into M1 would impede delivery. Existing Enrollment, SchoolLibrary and Payroll are the strongest later reuse candidates. Their full matrix/retry acceptance is still unverified.

**Alternatives considered**: Promise all 100 are technically implemented or accepted after scaffolding; postpone the entire collection until every optional device is available. Neither is justified.

## Resolution status

All Phase 0 choices required to implement M1 are resolved. Later category design gates are explicit sequencing work. Package compilation, new SQLite integration, manual UI checks and native provider checks are future implementation validation, not results of this planning command.
