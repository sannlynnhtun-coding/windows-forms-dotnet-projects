# Hardware Store Billing App

Requires Windows x64 and .NET 10 SDK/Desktop Runtime. From the repository root:

```powershell
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --create-practice --workspace hardware-review --fixture-version 1
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --practice --workspace hardware-review --title 10
```

Creation refuses an existing name. Workspaces created before hardware fixtures were added do not gain products automatically: use a new name, or use the scoped Catalog screen. The home screen also offers sample setup and title selection. These are synthetic cash transactions in USD, not bank payments.

Add Fictional metal bar x2.5 m and Fictional bolt x1 piece. At tax 0 and tender 10, Record payment produces total 9.25 and change 0.75. Saved receipt units and prices remain historical after catalog edits and restart. Expected stock is 7.5 m and 4 pieces.

Try a bolt quantity 0.5: the service rejects fractional whole items and leaves the cart intact. Insufficient tender/stock and a stale price revision also preserve the cart. Catalog opens this title's independent product scope. Accept the explicit price-refresh prompt before making a new attempt after a catalog price changes.

An uncertain response retains the exact payment request locally; Retry confirmation reuses its operation ID. Reopening recovers pending confirmation without submitting automatically. Cancellation is checked before commit; a committed operation can be recovered by retry. A reset is separately confirmed, backs up the existing marked practice workspace, and replaces every title's practice data in that workspace.

The fixture description is [title-10.json](../samples/title-10.json). Validation and remaining limits are recorded in [evidence](../../collection/evidence/10.md).
