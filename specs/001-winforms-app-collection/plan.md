# Implementation Plan: 100-App Collection — Business First

**Branch**: `main` (existing Git branch) | **Date**: 2026-11-23 | **Spec**: [spec.md](spec.md)

**Input**: Approved collection specification and capability matrix. setup-plan reports `001-winforms-app-collection` as its feature identifier; it did not switch the actual Git branch.

## Summary

Deliver 100 practice titles in seven ordered category milestones. Use explicit category navigation shells with independently owned complete workflows, preserving all 13 existing applications. Implement M1 first: BusinessPracticeSystem provides titles 1–20 with its own transactional SQLite store, actual PDF export, local order import, and two-branch file exchange. Preserve legacy schemas; do not dual-write to legacy databases. Verified legacy capabilities are reused where sufficient; schema-incompatible gaps use the new host, with decisions recorded in the reuse register.

This command produces design artifacts, not application code or tasks.md. M1 is ready for task breakdown. M2–M7 have fixed sequencing, category hosts, matrix scope and entry gates in [collection-roadmap.md](collection-roadmap.md); expand each category's domain design before its task breakdown rather than installing its unused dependencies now.

## Technical Context

**Language/Version**: C# / .NET 10, net10.0-windows; Python 3 for existing repository validation. global.json rolls forward within .NET 10; inspected SDK is 10.0.404.

**Primary Dependencies**: Native WinForms; explicit Microsoft.Extensions.DependencyInjection 10.0.15 convention; new M1 Microsoft.Data.Sqlite 10.0.0 and PDFsharp-GDI 6.2.0 baseline pins with package lock files, restore/build and vulnerability review before delivery. No ORM, web layer, broker or cloud service is required. See [research.md](research.md) for primary sources and license boundary.

**Storage**: Separate local practice SQLite database per new host/workspace, schema scripts owned under Shared/Database; original databases remain unchanged. Synthetic fixtures and JSON exchange files; generated databases/files under ignored artifacts paths or LocalAppData, never source directories.

**Testing**: Extend the current STA MigrationValidationSystem harness with explicit BusinessPracticeSystem checks and disposable real SQLite fixtures. Extend Python audit tests for inventory coverage and runtime profile parsing. Test calculations/policies at behavior boundaries, not trivial mirrors of setters or reversible UI edits.

**Target Platform**: Windows with .NET 10 desktop runtime; new M1 host x64 with Any CPU solution mappings retained. Existing x86 RealEstate and legacy report prerequisites remain as documented.

**Project Type**: Desktop application collection, with WinForms title workflows; no HTTP endpoints.

**Performance Goals**: On documented local test hardware with 10,000 catalog items and 50,000 sale lines, search and daily summary p95 <= 1 second across 20 warm requests; a 1,000-event file exchange <= 10 seconds. UI must repaint/cancel while background work runs. These are engineering targets to measure during implementation, not claims about current applications.

**Constraints**: Preserve providers, schemas, names, layouts, resources and legacy behavior. One complete workflow owner; synchronous Result<T> action method; immutable models; no cross-action service injection; explicit registrations; bounded retries; cancellation and multi-table transactions; zero warnings without suppressions. New shared helpers follow namespace Shared / DevCode conventions; action Result uses the existing <App>.Shared namespace convention understood by the harness.

**Scale/Scope**: 100 exact title entries in category counts 20/15/10/15/15/15/10. M1 is 20 title workflows in one new host, plus shared catalog maintenance and practice setup workflows. Practice datasets are isolated by title scope. Two local workspaces model distinct branches for title 20. No real payments or commerce-service calls.

## Constitution Check

| Gate | Before research | After design | Evidence / implementation obligation |
| --- | --- | --- | --- |
| Preserve existing apps, assets, providers and schemas | Pass | Pass | New independent store; legacy mappings refined in research/reuse register; no old schema or designer edits planned |
| Complete workflow ownership and flat action files | Pass | Pass | Explicit per-title owners in contracts/business-workflows.md; no action subfolders or cross-feature DTO reuse |
| Presentation separated from business/storage | Pass | Pass | Forms bind named request/result records; service-owned validation/transactions; shared capabilities have independent contracts |
| Exact action names and explicit DI | Pass | Pass | One public Result<ActionResponse> Action(ActionRequest) per service; Add<Action>Feature registration; no scanning |
| Database-first constraint when introducing EF Core | Pass | Pass | EF Core not introduced; direct ADO.NET and reviewed initial schema for new databases only |
| Formatting, warning-free builds and honest acceptance | Pass | Pass | Quickstart gates, updated audit coverage, runtime profiles and per-title evidence; Planned remains distinct from Accepted |
| Branch and task commit rules | Pass | Pass | Work remains on existing main; no automatic prefix; planning committed separately |

No constitution exceptions are needed. These are design conformity checks; implementation gates have not been executed for applications that do not yet exist.

## Project Structure

### Documentation (this feature)

```text
specs/001-winforms-app-collection/
  spec.md
  capability-matrix.md
  reuse-register.md
  plan.md
  research.md
  data-model.md
  collection-roadmap.md
  quickstart.md
  contracts/
    business-workflows.md
    business-exchange.md
    collection-index.md
  checklists/requirements.md
```

A later $speckit-tasks invocation creates tasks.md. Do not create implementation task checkboxes in this planning command.

### Source Code (planned repository additions)

```text
BusinessPracticeSystem/
  BusinessPracticeSystem.slnx
  README.md
  BusinessPracticeSystem/
    BusinessPracticeSystem.csproj
    Program.cs
    Features/
      Home/CollectionHome/
      Catalog/CatalogMaintenance/
      Catalog/PartyMaintenance/
      Practice/PracticeSetup/
      Business/<TitleWorkflow>/
    Shared/
      AppServices.cs
      Result.cs
      DevCode.cs
      Database/          # connection factory, schema scripts, initializer
      Catalog/           # independent catalog capability and contracts
      Stock/             # transactional stock capability and contracts
      Money/             # amount calculation and contracts
      Documents/         # PDF rendering and contracts
      PracticeData/      # fixture data and contracts
  samples/               # versioned synthetic fixture inputs, no live database
collection/
  applications.json      # 100 exact titles, host/entry/docs/status/evidence
  README.md              # generated readable index checked against JSON
  evidence/              # acceptance reports only after actual runs
```

**Structure Decision**: Match the existing outer solution/inner application convention. Every workflow contains its forms/designer/resources, <Workflow><Action>Service.cs, <Workflow>Models.cs, and <Action>Registration.cs directly. Existing toolbar, startup, and form resources remain untouched. Shared folders own reusable capabilities, not independent title workflows. Later category hosts follow the same layout. Do not add blank application projects for future milestones.

## Implementation Sequence

1. **Collection foundation**: Implement the 100-title index contract and consistency checks; add the new host to combined/individual solutions and legacy-compatible build/runtime inventory. Extend ownership-audit coverage and explicit startup/profile metadata before relying on new-host validation. Create the host, shared result conventions, explicit composition root, fixture-only workspace setup, and initial reviewed SQLite schema.
2. **First vertical slice — title 1**: Implement catalog maintenance, receipt/payment/stock transaction, restart/retry behavior, UI, documentation and deterministic fixture. Pass end-to-end evidence before multiplying title screens. The slice establishes only proven shared capabilities.
3. **Basic retail — titles 10, 12, 14, 16**: Add unit billing, books, persistent reorder thresholds, and barcode resolution with title-specific policies and scope isolation. Do not call title 1 action services from these workflows.
4. **Food and service — titles 2, 3, 4, 5**: Add medicine batches/expiry, table orders and settlement, cafe daily sales, bakery production/sale. Keep historical totals immutable. Preserve legacy counterparts and document why complete workflows use the new store. A separate Bakery daily-summary extension is optional reuse work and does not gate M1.
5. **Specialized stock — titles 6, 7, 9, 11, 15**: Add serial/IMEI identity, bin transfer, garment variants/returns, and compatibility lookup with transactional invariants.
6. **Business processing — titles 8, 13, 18, 19**: Add wholesale order dispatch/balance, supplied gold-rate pricing, purchase order/partial receipt, invoice/payment receipt PDF. Confirm file failures do not lose recorded documents.
7. **Integration — titles 17, 20**: Add versioned order import and idempotent branch exchange/conflict review using the contracts. Test two real local stores; no network or simulated database commits.
8. **M1 exit**: Complete all 20 per-title walkthroughs, invalid/failure/retry/persistence checks, evidence and governing gates. Report 20/20 only when all pass. Then expand and implement M2 before advancing to M3; keep full-collection status visible throughout.

Within each increment, deliver forms, action logic, transactions, samples, test evidence, title documentation, and inventory together. Do not treat scaffolding or a successful build as a delivered title.

## Cross-Cutting Implementation Decisions

- Use immutable action-specific records and typed in-process UI contracts, with fields and outcomes in [business-workflows.md](contracts/business-workflows.md). Input parsing and display stay in forms; domain validation and persistence stay in services.
- Capture monetary/quantity snapshots, request operation IDs, and receipt output within one database transaction. Replays with identical payload return the original response; reuse of an operation ID for different input returns InvalidData. Shared capabilities do not create independent transactions.
- Serialize writes using SQLite's write transaction; default command timeout 5 seconds, no automatic whole-action retry after an uncertain commit. User Retry retains the operation ID. Parameterized commands, scope-qualified keys, and database constraints enforce integrity.
- For cancellation, check before mutation and before commit. Roll back if cancellation precedes commit; after commit return/recover the committed operation outcome. Do not report cancellation as proof no write occurred. No Control is passed to a worker.
- Use real PDF output with temp-file/rename publication, retain immutable invoice/receipt snapshots for regeneration, and report export failure separately from already committed payment. No transaction spans file I/O and database commit.
- Store defaults in LocalAppData/WindowsFormsPractice/<Host>/<Workspace>; validation uses artifacts/practice/<Workspace>. Workspace names are a single validated path component. Explicit fixture setup may create only a new or marked practice workspace. Reset requires confirmation and never targets legacy or user-chosen arbitrary data.
- Keep title acceptance in collection inventory/evidence; do not reuse migration-status.json to claim product completion. Artifact links for undelivered applications are marked planned rather than asserted runnable.

## Validation and Rollout

Follow [quickstart.md](quickstart.md), including dependency restore, architecture/audit tests, formatting verification, affected builds, Debug/Release combined builds, harness rebuild, runtime checks, and per-title sample execution. Measure engineering targets only after correctness passes. Missing ACE/live legacy services remain explicit skips; they do not prevent the independent M1 host from running and do not count as native legacy acceptance.

Initial title data is synthetic and local. Publish M1 alongside existing apps without changing their startup or deployment settings. Rollback is removal of the new host/index registrations and retaining its user data for inspection; never downgrade or rewrite legacy schemas. For new database upgrades, back up the workspace, apply ordered schema scripts transactionally, and leave the original intact on failure. No remote deployment or external publishing occurs in this planning task.
