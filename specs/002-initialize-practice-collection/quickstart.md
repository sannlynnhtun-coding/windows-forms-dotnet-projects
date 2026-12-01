# Quickstart and Validation Guide

Run commands from the repository root in PowerShell. This guide describes implementation acceptance; planning alone does not establish runtime success.

## Prerequisites and isolated data

Use Windows x64, the .NET 10 SDK selected by global.json, .NET Desktop Runtime, Python 3 and initial NuGet restore access. Preserve existing report-helper prerequisites when testing report applications. New Business Practice workflows require neither a hosted database nor paid service. Read [Business Practice setup](../../BusinessPracticeSystem/README.md) and the shared [Turso contract](../../shared/TursoDatabase/README.md).

For Business Practice choose a new simple workspace name, open category home and explicitly create sample data. No-argument startup must not create/reset data. Retain the marked synthetic fixture business date 2026-11-23; do not substitute today's date in expected results. Reset only through confirmed practice reset, retaining its backup. Do not point acceptance checks at personal/non-practice files or databases.

## Metadata and source gates

```powershell
python tooling/validate_collection.py --check
python tooling/validate_collection.py --find 1
python -m unittest discover -s tooling -p test_collection.py
python -m unittest discover -s tooling -p test_runtime_profiles.py
python tooling/audit_architecture.py
python tooling/audit_turso.py
```

Expected: 100 exact ordered titles, category counts 20/15/10/15/15/15/10, valid implemented paths and generated index, and no architecture/provider violations. Current planning baseline is four In progress and 96 Planned, zero Accepted; do not require planned title projects to exist. The original matrix status column is historical; current status comes from collection/applications.json. These checks establish metadata/structure, not full feature correctness.

## Build and run the existing M1 host

```powershell
dotnet build BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -warnaserror
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release --no-build
```

Follow [title 1](../../BusinessPracticeSystem/docs/01-supermarket.md), [title 10](../../BusinessPracticeSystem/docs/10-HardwareBilling.md), [title 12](../../BusinessPracticeSystem/docs/12-BookstoreSales.md) and [title 14](../../BusinessPracticeSystem/docs/14-StationeryStock.md). Expected: actual catalog/checkout or stock outputs, visible units/currency, immutable receipts or referenced movements, and save/close/reopen persistence. Test insufficient stock, duplicate identity or invalid quantity as applicable. Retry the same confirmation and verify no duplicate posting. Simulate an unavailable database/output safely on a disposable workspace and confirm clear failure/no partial changes. Record actual observations; old pre-Turso evidence is not a new pass.

## Per-title acceptance after implementation

Use [workflow route contracts](contracts/workflow-ui.md), [data model](data-model.md), [file contracts](contracts/file-exchange.md) and each original matrix fixture. Execute every core workflow, one invalid/illegal action, one applicable resource failure and restart/persistence. Scheduling tests include competing reservations; stock/financial tests include atomic failure and replay. Utilities inspect actual files/media/decoding/transfer hashes. Games cover terminal outcomes and repeated restart. Label all fixture services on screen and in documentation.

For title 20 use two separately marked workspaces/branch IDs, exchange both directions and replay identical files; counts and balances must not duplicate. Make concurrent catalog edits, observe Pending conflict, resolve explicitly and verify convergence. For title 19 open the actual PDF and compare its totals. For backup/restore use a separate disposable target and verify restored records. Measure M1 engineering budgets on documented hardware/datasets before claiming them passed.

Write results under collection/evidence, add current evidence references to metadata, regenerate the index with --write-index, then rerun --check. Accepted requires reviewer verification of actual results plus required repository gates; a validator that sees an evidence filename cannot make this decision.

## Repository-wide application delivery gates

```powershell
python -m unittest discover -s tooling -p test_architecture_audit.py
dotnet run --project tooling/TursoDatabaseChecks -c Release
dotnet run --project tooling/CodeFormattingSystem -- .
dotnet build WindowsFormsSystem.slnx -c Debug -warnaserror
dotnet build WindowsFormsSystem.slnx -c Release -warnaserror
dotnet build tooling/MigrationValidationSystem -c Release -warnaserror
python validate_runtime.py
```

Expected: zero warnings/errors, successful registered runtime checks and no unresolved architecture/provider violations. After C# formatting changes apply the solution and both tooling-project native whitespace commands documented in [formatting instructions](../../tooling/CodeFormattingSystem/README.md), then rerun its checker. Use affected-application behavior tests for focused changes; do not rerun broad gates without a changed scope or unresolved failure.

Record revision, environment/provider, fixture version/date, commands, observed results, timings and any unavailable prerequisites in evidence. Skipped/blocked checks remain explicit and cannot support Accepted. Close each milestone only when its exact count is Accepted. Stop local processes started solely for validation.

## Planning-only validation

Check local Markdown targets, active .specify/feature.json resolution, all 100 routing identities and all mandatory plan sections. Run metadata and read-only architecture/Turso checks; no new application builds or runtime acceptance is claimed by this planning task. Continue with $speckit-tasks for the prerequisite/M1 scope and preserve later category entry gates.
