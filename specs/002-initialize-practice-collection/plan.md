# Implementation Plan: 100 Windows Forms Practice Applications

**Branch**: `main` (existing; unchanged) | **Date**: 2026-12-01 | **Spec**: [spec.md](spec.md)

**Input**: specs/002-initialize-practice-collection/spec.md and its normative title matrix. The setup script's feature identifier resolves the directory independently of the actual Git branch.

## Summary

Preserve all 14 existing applications (the 13 original apps plus `BusinessPracticeSystem` as the Collection Index & Launcher Hub) and deliver each M1 title (1–20) as its own **standalone Windows Forms MVP project** under `practice-apps/<NN>-<ProjectName>/` (registered in `WindowsFormsSystem.slnx`). Each standalone MVP project references `shared/TursoDatabase/TursoDatabase.csproj`, owns its own WinForms UI, action-folder/`Tasks/` workflow orchestration, `FeatureManager.AddFeatures` DI registration, `Shared/Result<T>`, local Turso database schema, and disposable sample fixture. Titles 1, 10, 12 and 14 are In progress; 96 titles are Planned and none are Accepted. Keep the original capability matrix as title authority and `collection/applications.json` as delivery status authority.

This plan produces design artifacts only. It does not adopt the earlier tasks, change application code, or mark any title accepted. Generate a new tasks.md for this feature next, beginning with governance/inventory alignment and M1; later category task groups require their recorded domain design entry gates.

## Technical Context

**Language/Version**: C# targeting net10.0-windows for WinForms, net10.0 for shared Turso infrastructure; Python 3 for repository validators; PowerShell for spec-kit. Use the repository global.json SDK selection.

**Primary Dependencies**: Existing native WinForms, Microsoft.Extensions.DependencyInjection 10.0.15, PDFsharp-GDI 6.2.0 in Business Practice; Dapper 2.1.89 and Turso.Data.Sqlite.Provider 0.8.3 owned only by TursoDatabase. Preserve existing application/report package pins. No new ORM, server, broker, or package upgrade is proposed.

**Storage**: Application-owned Turso databases and configuration. Business Practice keeps separate marked workspace files, title scopes and five reviewed embedded schema scripts. JSON fixtures/exchange and generated PDFs stay in designated disposable/output directories. Existing non-practice schemas and data are preserved. Schema changes needed for new capabilities must be explicitly designed as additive practice-store changes with compatibility checks; this plan does not authorize legacy schema migration.

**Testing**: Existing Python collection, architecture, Turso, and runtime-profile tests; STA MigrationValidationSystem behavior checks with real disposable databases; TursoDatabaseChecks; title-specific WinForms walkthroughs and output inspection. Maintain current tests and add meaningful transaction/conflict/illegal-action coverage at workflow boundaries.

**Target Platform**: Windows x64 with .NET 10 Desktop Runtime/SDK. Preserve per-application platform settings and the separate .NET Framework Crystal report helper prerequisites where applicable.

**Project Type**: Desktop application collection with shared database library and validation tools; no HTTP service.

**Performance Goals**: Engineering targets to measure, not specification success claims: M1 product search/daily summary p95 <= 1 second over 20 warm requests with 10,000 products/50,000 sale lines; 1,000-event local exchange <= 10 seconds. Long operations must leave the UI responsive and cancellable. Record machine, data size and timings in acceptance evidence; later utilities/games receive resource-specific budgets at their entry gate.

**Constraints**: Current rules.md and referenced global rules govern conflicts with historical designs. Preserve names, designer/resource identities, database configuration and behavior. Constructor injection, existing Shared.Result<T>, immutable named models, parameterized SQL, transactions, cancellation, safe diagnostics and clear outcomes are mandatory. No cross-action service injection, assembly scanning, warning suppression or duplicate provider plumbing.

**Scale/Scope**: 100 title IDs in seven counts 20/15/10/15/15/15/10; 14 existing application projects; four M1 workflows partially delivered. Planned category hosts remain proposals until their category design gates. Single-user practice except matrix multi-party scenarios. No live payment/travel/clinical service integration.

## Constitution Check

| Gate | Before research | After Phase 1 design | Evidence / obligation |
| --- | --- | --- | --- |
| Preserve applications, assets, contracts and stored data | Pass | Pass | Continue current hosts; use isolated fixtures; no legacy schema conversion |
| Complete workflow ownership and thin forms | Pass | Pass | UI contract and per-title workflow map; no generic cross-title feature service |
| Result outcomes, immutable models and dependency injection | Pass | Pass | Existing Result reused; expected failures terminate orchestration; cancellation propagates |
| Current global layout/registration precedence | Pass with documented summary drift | Pass with prerequisite alignment | Research decision 3; update stale constitution/inventory before restructuring touched code; no rule waiver |
| Shared database ownership and transaction lifetimes | Pass | Pass | Form -> feature -> app adapter -> TursoDb; no new direct provider references |
| No EF Code First or speculative infrastructure | Pass | Pass | Existing SQL resources; no EF introduced |
| Honest evidence, zero warnings and preserved resources | Pass | Pass | Quickstart gates; status contract prohibits acceptance without actual scenario evidence |
| Exact branch and focused task commits | Pass | Pass | Stay on main; separate planning commit; stage only task files |

These gates assess the proposed design. Current audit or build results do not certify all 100 workflows. Constitution text that summarizes old flat-layout/DI conventions must be synchronized under authoritative global precedence during prerequisites; no exception is requested or assumed.

## Project Structure

### Documentation (this feature)

```text
specs/002-initialize-practice-collection/
  spec.md
  plan.md
  research.md
  data-model.md
  collection-roadmap.md
  quickstart.md
  contracts/
    collection-index.md
    workflow-ui.md
    file-exchange.md
  checklists/requirements.md
  tasks.md                     # next command; not generated by this plan
```

The normative title matrix and historical reuse register stay in specs/001-winforms-app-collection. Their old plan, contracts and tasks are reference material only where explicitly adopted here.

### Source Code (repository root)

```text
practice-apps/                  # standalone per-title WinForms MVP projects (M1: 01..20)
  01-SupermarketBilling/
    01-SupermarketBilling/
      01-SupermarketBilling.csproj
      FeatureManager.cs
      GlobalUsings.cs
      Program.cs
      Features/<Group>/<Workflow>/<Action>/Tasks/
      Shared/
  ...
  20-RetailReturns/
BusinessPracticeSystem/BusinessPracticeSystem/
  Features/Home/CollectionHome/ # Collection Index & Launcher Hub
  Features/Practice/PracticeSetup/
  Shared/                       # Shared Turso/catalog/stock/money reference
shared/TursoDatabase/           # Shared Turso provider library
```
  Shared/Database/Schema/
  Shared/PracticeData/
  Shared/AppServices.cs
BusinessPracticeSystem/docs/
BusinessPracticeSystem/samples/
shared/TursoDatabase/
collection/applications.json
collection/README.md
collection/evidence/
architecture/workflow-ownership.json
architecture/migration-status.json
tooling/MigrationValidationSystem/
tooling/TursoDatabaseChecks/
tooling/validate_collection.py
tooling/audit_architecture.py
tooling/audit_turso.py
validate_runtime.py
WindowsFormsSystem.slnx
```

**Structure Decision**: Extend current owners and existing shared capabilities. For new or aligned complex action workflows, use Features/<Group>/<Feature>/<Action>/ with its orchestration outside Tasks/ and responsibility tasks inside Tasks/, retaining filenames and public identities. The actual group/feature names come from the inventory rather than the illustrative tree. Consolidate touched registrations in the owning FeatureManager.AddFeatures under current global precedence, preserving explicit mappings/lifetimes/order and avoiding a second dispatch path. Add new category projects to the solution, project registry and validators together at their entry gate.

## Delivery and Verification Strategy

1. Reconcile governing-rule summaries, actual ownership and the four existing title evidence sets. Record current deficits; do not reset status or overwrite historical evidence. Update validators with focused negative fixtures if the ownership format changes.
2. Complete the four existing workflows' acceptance checks, including failure/retry/persistence and regression checks. Reuse stock/catalog/money ownership for remaining M1 titles. Follow the per-title dependency groups and matrix tests in [collection-roadmap.md](collection-roadmap.md).
3. Deliver each subsequent category only after the prior category is fully Accepted and the next domain design entry gate passes. Keep each title independently runnable/documented even if one host serves many titles.
4. For every title, execute its matrix positive case, relevant invalid/illegal action, applicable resource failure, restart or save/reopen and retry/conflict cases. Add targeted tests where behavior risks justify them. Record observed results and limits, not a file-existence proxy for acceptance.
5. Before repository-wide application delivery, pass architecture/Turso checks, formatting, Debug/Release zero-warning builds and runtime validation. Use [quickstart.md](quickstart.md) for commands and reporting. Planning itself uses document/metadata checks only.

## Requirement Traceability

| Requirements | Design and delivery evidence |
| --- | --- |
| FR-001, FR-002; SC-001 | Collection contract, exact-title matrix comparison and generated index check |
| FR-003, FR-004, FR-006; SC-002, SC-003 | 100-row workflow map, original fixtures and per-title walkthrough/evidence |
| FR-005, FR-013; SC-004 | Scoped persistence, operation ledger, sample reset and real failure/restart tests |
| FR-007, FR-008; SC-005 | Current inventory, candidate reuse review and explicit gap register |
| FR-009, FR-010 | File contracts, real local outputs, visible fixture labels and integration limits |
| FR-011, FR-012; SC-006 | Status transition contract and ordered milestone exits |
| FR-014, FR-015 | Domain entry gates, resource conflicts, supplied values and fictional clinical/financial data |

## Complexity Tracking

No governing-rule exception or added architecture layer is needed. Summary drift is resolved by applying current authority, not by waiving it. No implementation work is claimed complete by this document.
