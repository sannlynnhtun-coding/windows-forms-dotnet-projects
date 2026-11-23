# Bookstore Management System

Requires Windows x64 and .NET 10 SDK/Desktop Runtime. Run these separate commands from the repository root:

```powershell
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --create-practice --workspace bookstore-review --fixture-version 1
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release -- --workspace bookstore-review --title 12
```

Creation refuses overwrite. Use a fresh simple workspace name if it already exists. Existing workspaces are not automatically reseeded when a title is added. Data is under LocalAppData/WindowsFormsPractice/BusinessPracticeSystem/<workspace>. No server, real bank/payment service, or paid account is required.

Alternatively start without arguments, enter the workspace name on the collection home, create sample data if needed, and select Bookstore Management System. The workspace, title and USD synthetic cash context appear on the screen.

## Books and receiving

The fixture has BOOK-A / Fictional Atlas / Ada Example at 2.50 with 5 copies and BOOK-B / Fictional Stories / Bo Example at 3.00 with 4 copies. The second book demonstrates optional publisher and a synthetic ISBN field; its PRACTICE-002 identifier is fictional, not a claim of an assigned ISBN. Search matches SKU, title, author or ISBN. Search/refresh reselects saved records; save any edits first.

Select BOOK-A, set Copies to receive to 2 and click Receive copies. Its balance becomes 7; BOOK-B stays 4. Select New book to enter a SKU, required title/author, optional ISBN/publisher, price with up to four decimal places and availability. Save book returns its saved revision. An existing row can be edited and saved; a stale revision requires refreshing/reselecting instead of overwriting a newer edit. A new book starts with no stock until copies are received. Books are whole copies.

## Checkout and saved sales

On New sale, add Fictional Atlas x2 and Fictional Stories x1. With tax 0 and cash tender 10, Record book sale creates total 8.00, change 2.00, and remaining copies 5 and 3. The screen switches to Saved sales and displays the receipt. Payments are cash/tender arithmetic in a practice database.

Saved sales loads the latest 100 receipts for the checked business date; uncheck Only this business date to load the latest 100 overall. After changing the filter, click Load saved sales. Receipt references, titles, units, quantities, prices, totals and change are stored snapshots. Editing today's book price/title does not change old receipts. Close the process and reopen the same workspace to inspect them again.

An empty title/author, insufficient copies/tender, fractional copy from an external caller, duplicate SKU or stale price is rejected without a partial write. Inputs/cart remain available. A stale sale price requires an explicit choice to refresh cart prices before a new attempt. A system failure retains the exact request: Retry confirmation recovers the original result without repeating the save, receipt or sale. While confirmation is uncertain, editing is disabled. Restart loads that retained request but does not submit it automatically. Cancel pending work requests precommit cancellation; retry resolves any interrupted confirmation.

The home setup workflow offers separately confirmed reset with an original-data backup; it affects all titles in that marked workspace. It is not needed for this walkthrough. Keep review workspaces for inspection.

See [fixture description](../samples/title-12.json) and [validation evidence](../../collection/evidence/12.md). Title 12 remains In progress until the full M1 acceptance gates pass.
