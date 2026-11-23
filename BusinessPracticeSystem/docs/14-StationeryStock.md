# Stationery Store Inventory System

Requires Windows x64 and .NET 10 SDK/Desktop Runtime. From the repository root run the separate commands:

```powershell
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --create-practice --workspace stationery-review --fixture-version 1
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --workspace stationery-review --title 14
```

Creation refuses overwrite: choose a fresh simple workspace name if needed. Existing workspaces are not automatically reseeded when a title is added. Data is stored under LocalAppData/WindowsFormsPractice/BusinessPracticeSystem/<workspace>. No server, payment provider or account is required. The home screen can also open title 14 for this workspace.

## Threshold, issue and receive walkthrough

The fixture has PENCIL / Fictional pencils with 5 pieces and RULER / Fictional ruler with 8 pieces. Neither has a configured reorder level initially. Choose PENCIL, enter reorder level 4 and click Save reorder level. Low stock is available quantity strictly below the persisted level. A blank/unconfigured level does not flag an item; level 0 is valid. Inactive products are excluded from low-stock results.

Enter quantity 2 and movement reference PRACTICE-ISSUE-001, then Issue stock. PENCIL becomes 3; RULER stays 8. Low stock shows PENCIL with available 3 below level 4. Enter reference PRACTICE-RECEIVE-001, keep quantity 2 and click Receive stock. PENCIL returns to 5 and disappears from Low stock. All / search shows the full stock list again. Set level 5: equality is not low. Close and reopen the same workspace: balances and configured level remain.

All / search uses the product name or SKU; Low stock is the complete active low-stock list regardless of search text. On hand and Available are shown separately; active reservations reduce availability. The Catalog button opens only this title's product maintenance. Add or edit product name, SKU, unit, price and availability there; return and refresh before a threshold edit if the product changed elsewhere.

## Validation and recovery

Thresholds are nonnegative with up to three decimal places. Movement quantities must be positive with up to three decimals; piece/unit items require whole counts. Measured units m, kg, g and litre support three decimals. Every receive/issue requires a reason/reference; the success area displays that reference, resulting on-hand balance and a unique confirmation ID. The entered reference is retained in the immutable operation response. Reusing a reason for another intentional movement is allowed; retry identity is the unique confirmation ID.

Insufficient available stock, blank reference, negative/unsupported quantities, unknown products and stale threshold revisions are rejected without partial changes. Input is retained. Use All / search to refresh/reselect the current revision before confirming a changed threshold. Low-stock refresh may remove the selected row after it has been replenished; choose All / search to see it again.

An uncertain system result retains the exact request and disables editing. Retry confirmation uses the same operation ID and recovers a committed outcome without posting again. Restart loads this intent but never submits it automatically. Cancel pending work requests cancellation before confirmation. Shared stock primitives record an inventory issue as a stock Dispatch movement associated with the IssueStationeryStock operation, without a sale or an external carrier action. No schema change was needed.

Sample setup/reset is separately confirmed from the home and retains a backup; reset affects every title in that marked workspace. It is not needed for the walkthrough. Keep review workspaces for inspection.

See [sample data](../samples/title-14.json) and [validation evidence](../../collection/evidence/14.md). Title 14 remains In progress until full M1 acceptance gates pass.
