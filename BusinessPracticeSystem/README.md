# Business Practice System

## Application overview

Open the practice collection, choose a delivered title, and work with its local practice workspace. Open [BusinessPracticeSystem.slnx](BusinessPracticeSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [CollectionHome workflow](BusinessPracticeSystem/Features/Home/CollectionHome) to find [CollectionHomeForm](BusinessPracticeSystem/Features/Home/CollectionHome/CollectionHomeForm.cs).

## Sign-in

Username and password are not required. The application opens Home directly.

The title 1 MVP is runnable: supermarket catalog, cart/payment, immutable saved receipts, retry/rollback recovery, and marked synthetic workspace creation/reset. Each marked workspace uses its own SQLite-compatible database file, opened by the embedded Turso engine and queried through Dapper. Workspace setup, reset, and backups operate on those local files. Hardware billing (title 10) is also implemented with measured and whole units. Bookstore management (title 12) adds book metadata, receiving, checkout and dated sales history. Stationery inventory (title 14) adds reorder levels, referenced stock movements and low-stock reporting. The other titles remain planned until their workflow tasks are implemented.

Requires Windows x64 and .NET 10 SDK/Desktop Runtime; initial NuGet restore needs network access. No MySQL, SQL Server, ACE, Crystal runtime or paid service is needed by the new host.

See [stationery setup and walkthrough](docs/14-StationeryStock.md), [bookstore setup and walkthrough](docs/12-BookstoreSales.md), [hardware setup and walkthrough](docs/10-HardwareBilling.md), [title 1 setup and walkthrough](docs/01-supermarket.md), the [collection index](../collection/README.md), and [recorded MVP evidence](../collection/evidence/01.md).

```powershell
dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -c Release
```

No-argument startup opens the category home without creating/resetting data. Choose a simple workspace name, then Create / reset sample data. Creation refuses overwrite; confirmed Reset retains the original as a backup. Payments are simulated cash/tender arithmetic, not bank transactions. Keep the exact pending confirmation until Retry resolves it.

Actual engineering checks and their limits are in the evidence document. No claim of full M1 or production readiness follows from the MVP. Dependencies and notices are in THIRD-PARTY-NOTICES.md.
