# Quickstart and Validation Guide

## Current state

This planning command creates documentation only. BusinessPracticeSystem, its sample files, collection inventory/checker, and BusinessPracticeChecks are planned additions and do not exist yet. Commands under **After M1 implementation** are an executable acceptance target, not commands reported as passing now. Existing 13 applications keep their README prerequisites and run instructions.

## Prerequisites

Windows, .NET 10 SDK/desktop runtime, PowerShell, Python 3, and NuGet access for first restore. global.json chooses the installed .NET 10 feature band. New M1 host requires no MySQL, SQL Server, ACE, Crystal Reports or paid account. Legacy applications retain those dependencies; the combined solution still builds the existing compatibility report helper. Package/version/license choices are in research.md; actual restore/compatibility and package-audit results must be captured during implementation.

Run commands below from repository root. Use only artifacts/practice for these disposable validation workspaces. Do not point fixture reset, restore, or exchange tests at an original application database.

## Validate planning artifacts now

```powershell
& ./.specify/scripts/powershell/check-prerequisites.ps1 -Json
& ./.specify/scripts/powershell/resolve-template.ps1 plan-template -Json
```

Expect the current feature directory and composed template to resolve, and plan.md/research.md/data-model.md/quickstart.md/contracts to be discoverable. Recheck no unresolved design markers remain in authored artifacts and all relative documentation links resolve. No extension hooks are currently configured.

## After M1 implementation — prepare and run

```powershell
dotnet restore WindowsFormsSystem.slnx
dotnet build BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -warnaserror
New-Item -ItemType Directory -Path artifacts/practice -Force | Out-Null
$env:WINDOWS_FORMS_PRACTICE_ROOT = (Resolve-Path artifacts/practice).Path
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release --no-build -- --create-practice --workspace m1-review --fixture-version 1
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release --no-build -- --title 1 --workspace m1-review
```

Expect a summary from creation and a title-1 checkout screen with the fixed sample catalog. Re-running --create-practice for that workspace must refuse overwrite. Use the interactive Practice Setup reset preview only for a marked disposable workspace. No arguments should open category home without modifying data.

### Deterministic fixture version 1

Each title receives its own isolated scope with fixed GUIDs, UTC timezone, business date 2026-11-23, USD and documented rates. The automated harness injects TimeProvider for deterministic dates. Manual walkthroughs can select the displayed practice business date without changing the OS clock. Default quantities/prices below are overridden only by a documented title-specific fixture.

| Case | Fixture / steps | Expected result |
| --- | --- | --- |
| Basic sale (1) | A: stock 10, price 2.50; B: stock 5, price 3.00; buy A x2 and B x1; tender 10.00; tax 0 | Total 8.00, change 2.00, stock A=8/B=4; one receipt |
| History/retry (1,4) | Repeat submission with same OperationId; reopen; edit current A price to 9.00; read original receipt and daily summary | One sale only; original line remains 2.50 and original total 8.00; daily count 1/revenue 8.00 in that scope |
| Expiry (2) | One batch expires 2026-11-22, one 2026-11-24; attempt dispense at practice date | Expired rejected; valid batch reduced only once |
| Table isolation (3) | Open T1 and T2; settle T1 | T1 settled with one receipt; T2 still open |
| Bakery (5) | Stock 2; receive production 3; sell 2 at 2.50; change current price | Stock 3; historical daily sale total remains 5.00 |
| Serial / IMEI (6,11) | Two units; sell first; attempt duplicate identity/second sale | First sold once, second still available; invalid or duplicate identifier rejected |
| Transfer (7) | Bin A=10, B=2; transfer 3 A->B, then inject failure between balance updates | Successful state A=7/B=5; failed transfer leaves both balances unchanged |
| Wholesale (8) | Order 3 units with 2 available, then 2-unit order at 2.50 and payment 2.00 | First dispatch fails unchanged; second dispatch balance 3.00 after payment |
| Variants (9) | Same style with two sizes/colors; sell and return one line | Only selected variant changes; second full return rejected |
| Unit/book/barcode (10,12,16) | Distinct units/books, text barcode 000123 and unknown code | Receipt retains chosen unit/book; 000123 resolves without losing zeros; unknown scan changes no cart |
| Jewelry (13) | 2 grams, supplied 10.00/gram for chosen purity/date, making 3.00, tax 0 | Itemized 23.00 bill with weight, rate, charge and date retained |
| Threshold (14) | Balance 5, threshold 4; issue 2 then receive 2 | Balance 3 is low; balance 5 is not; threshold survives reopen |
| Parts (15) | Compatible model/year and a different model | Search excludes incompatible mapping; sale updates selected part |
| Fulfillment (17) | Import example in business-exchange.md twice; pick, pack, dispatch; repeat dispatch OperationId | Import counts 1 then 0 new; one stock consumption and one simulated dispatch |
| Procurement (18) | Order 10; receive 4; retry same receipt, then attempt receipt 7 | Received 4/outstanding 6; replay unchanged; overreceipt rejected |
| Invoice/PDF (19) | Lines subtotal 8.00, tax 10%, payment 5.00; export invoice and receipt | Total 8.80, balance 3.80; both actual PDF files open with correct references; blocked destination fails without losing payment |
| Branches (20) | Two marked workspaces with fixed distinct IDs; each receives 10 and sells 2; exchange both directions twice | Each branch balance 8, sum 16; sale facts not duplicated; concurrent catalog edits create conflict until explicit resolution converges |

Create branch workspaces m1-branch-a/m1-branch-b using fixture version 1 with distinct persisted branch identity derived from the workspace name. Both have the same fixed product IDs and a common initial catalog revision; every scope has deterministic fixture keys. Their title-20 UI must show which branch is local. Select local files using contract limits; no cloud account required.

### Automated behavior checks

Extend the existing harness to implement these commands explicitly before documenting them as available:

```powershell
dotnet build tooling/MigrationValidationSystem/MigrationValidationSystem.csproj -c Release -warnaserror
dotnet run --project tooling/MigrationValidationSystem/MigrationValidationSystem.csproj -c Release --no-build -- BusinessPracticeSystem/BusinessPracticeSystem/bin/Release/net10.0-windows/BusinessPracticeSystem.dll --feature-tests
python tooling/validate_collection.py --check
```

Run real SQLite transactional fixtures for sale/stock/serial/reservation/document/replay/branch cases. Inject file/command failures at meaningful boundaries and verify unchanged previous state. Validate precommit cancellation, successful-commit response recovery, stale revisions and scope isolation. Add metadata tests for inventory omissions/profile defaults and title counts. Actual PDF opening, WinForms navigation and simulation labels require manual evidence in addition to automated checks.

## Repository-wide delivery gate

```powershell
python tooling/audit_architecture.py
python -m unittest discover -s tooling -p test_architecture_audit.py
dotnet run --project tooling/CodeFormattingSystem -- .
dotnet format whitespace WindowsFormsSystem.slnx --no-restore --verify-no-changes
dotnet format whitespace tooling/MigrationValidationSystem/MigrationValidationSystem.csproj --no-restore --verify-no-changes
dotnet format whitespace tooling/CodeFormattingSystem/CodeFormattingSystem.csproj --no-restore --verify-no-changes
dotnet build WindowsFormsSystem.slnx -c Debug -warnaserror
dotnet build WindowsFormsSystem.slnx -c Release -warnaserror
dotnet build tooling/MigrationValidationSystem/MigrationValidationSystem.csproj -c Release -warnaserror
python validate_runtime.py
python build_all.py --solutions --rebuild
```

After C# edits, apply required whitespace/global formatters before these verification commands, following rules.md and tooling/CodeFormattingSystem/README.md. Restore both tooling projects if their assets are missing before formatting/building. Audit output rewrites architecture/migration-status.json; review that output intentionally. Runtime profile metadata and ownership additions must be present and the embedded inventory harness rebuilt. Inapplicable legacy modes are reported as such, not silently treated as domain success. Keep all warnings at zero without suppression.

## Acceptance evidence

For each ID 1–20 capture the exact matrix scenario, at least one invalid/illegal action, dependency failure, retry/transaction result, save-close-reopen, screenshots or output references, source commit, environment and pass/fail/skip. Use collection/evidence/<two-digit-id>.md and actual output paths under artifacts. Every title's README walkthrough must be independently usable. Record measured search/summary/import targets separately from correctness results.

All M1 scenarios and governing checks must pass before status Accepted and 20/20 is reported. Missing mandatory native legacy-provider checks block only acceptance claims for those legacy paths; they are not required for a new independent-host claim. Clear WINDOWS_FORMS_PRACTICE_ROOT from the shell after review. Do not delete or move the user-data directory as cleanup; disposable workspaces remain available for inspection.
