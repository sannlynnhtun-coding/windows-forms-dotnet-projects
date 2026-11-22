# 01 — Supermarket Billing & POS System

## Setup and launch

Requires Windows x64, .NET 10 SDK/Desktop Runtime. No external database service, ACE or report runtime is needed.

From repository root:

```powershell
dotnet restore BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj
dotnet build BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -warnaserror
New-Item -ItemType Directory -Path artifacts/practice -Force | Out-Null
$env:WINDOWS_FORMS_PRACTICE_ROOT = (Resolve-Path artifacts/practice).Path
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release --no-build -- --create-practice --workspace supermarket-demo --fixture-version 1
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release --no-build -- --title 1 --workspace supermarket-demo
```

Creation refuses an existing workspace. Choose a fresh name or use Sample setup and explicitly confirm Reset; the original is retained in a backup. Never select an original application database. Without an override, data lives under LocalAppData/WindowsFormsPractice/BusinessPracticeSystem/<workspace>.

## Repeatable scenario

1. Fresh fixture: A costs 2.50, stock 10; B costs 3.00, stock 5. All records are fictional. Business date starts 2026-11-23 and is selectable; currency is USD.
2. Select A, quantity 2, Add item. Select B, quantity 1, Add item.
3. Tax 0, cash tender 10.00, Record payment.
4. Receipt total is 8.00, change 2.00; A stock is 8 and B stock 4. A receipt reference is saved once.
5. Close and reopen the same workspace. Select the saved receipt; prices and totals remain unchanged.
6. Open Catalog, change A price to 9.00 and save. Saved receipt still shows 2.50; a cart captured before the edit requires explicit refreshed-price confirmation.

Insufficient tender/stock and invalid quantities show messages without posting a partial sale. Input remains available for correction. If confirmation is interrupted, Retry confirmation retains the exact request and operation identity. Pending confirmation is retained in the selected practice workspace across restart; editing is blocked until that outcome is recovered. Saved receipt history shows the latest 20 receipts.

The payment is a synthetic tender calculation; no bank/processor is contacted. Barcode values in the catalog preserve leading zeros; dedicated barcode-image decoding is outside title 1.

## Focused validation

```powershell
dotnet build tooling/MigrationValidationSystem/MigrationValidationSystem.csproj -c Release -warnaserror
dotnet run --project tooling/MigrationValidationSystem/MigrationValidationSystem.csproj -c Release --no-build -- BusinessPracticeSystem/BusinessPracticeSystem/bin/Release/net10.0-windows/BusinessPracticeSystem.dll --practice-check SupermarketCheckout
python tooling/validate_collection.py --check
```

Fixture checks exercise actual SQLite transactions, retry/changed-payload behavior, stale prices, historical receipts, shortage/tender rejection, injected partial-write/lost-response failures, cancellation and reopen. Native UI and repository-wide validation results are recorded separately in collection/evidence/01.md. Do not infer all M1 titles are implemented from this title's checks.

Clear the override when finished with `Remove-Item Env:WINDOWS_FORMS_PRACTICE_ROOT`. Retain disposable review workspaces for inspection.
