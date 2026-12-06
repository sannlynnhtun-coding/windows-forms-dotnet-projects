# Bistro POS — 03-RestaurantPos

## Overview

A .NET 10 Windows Forms restaurant practice application using the repository's common Turso class library. [PRD](PRD.md) · [Grok requirements conversation](https://grok.com/c/451386fe-ac28-4b38-ba53-53830d5604e2) · [Approved HTML prototype](prototype/index.html)

## Workflow locations

In Solution Explorer, open [Features → Login → SignIn](03-RestaurantPos/Features/Login/SignIn) for the login form and sign-in workflow. Open [Features → Home → Overview](03-RestaurantPos/Features/Home/Overview) for the dashboard and its load workflow.

## Demo sign-in

| Role | Username | Password |
| --- | --- | --- |
| Manager | `manager` | `manager123` |
| Waiter | `waiter` | `waiter123` |

These accounts are for the local practice app.

## Run

From the repository root:

```powershell
dotnet run --project practice-apps/03-RestaurantPos/03-RestaurantPos -c Release
```

The default data file is `%LOCALAPPDATA%/WindowsFormsPractice/03-RestaurantPos/restaurantpos.db`. Starting the app creates the additive restaurant schema and seeds its initial menu/tables once. Back up valuable data with the app closed before first use.

1. Open **Tables & orders**, select a table, or start a counter order. Occupied tables resume their existing order.
2. Search/filter the menu, choose quantity and an optional kitchen note, then add items. The order preserves name/price snapshots.
3. Send new items. **Kitchen queue** advances Sent → Preparing → Ready → Served; repeated send does not duplicate tickets.
4. Open **Cash payment**. Insufficient cash is rejected; successful checkout displays a receipt and change and releases the table. Retrying the same paid order returns the existing receipt.
5. **Daily report** includes only settled payments for the selected Asia/Rangoon day. Unserved kitchen tickets remain after payment.

Managers can create/edit menu items and availability and void draft items with a required audited reason. Cancel only empty/all-voided orders. Tax is fixed at zero; existing legacy tax settings are retained but are not applied. No card processing or physical printing is implemented.

## Approved design and ownership

The HTML + Tailwind CSS + jQuery prototype was reviewed and approved in chat on December 5, 2026 before the native redesign. It is an in-memory visual demonstration, uses CDN dependencies, and requires internet access for Tailwind/jQuery. Native Forms use the same ivory/green direction and native controls; prototype behavior does not prove native correctness.

Separate forms: Login, Dashboard, Tables, Order (`RestaurantPosForm` retains its existing class name), Billing, Menu Management, Kitchen Display, Daily Reports, Settings, and Void Reason. Close dialogs with their native title-bar close controls; action dialogs also offer a return/keep action.

Order, kitchen, menu, and sales workflows have separate owners under `Features/Service`, `Features/Catalog`, and `Features/Reports`. Each write action's main service validates the session/input, checks business state within a transaction, calls its persistence task, and commits only on success. Tasks return the existing Result type and never advance the workflow. Shared menu reads and receipt contracts have explicit owners under `Shared/`.

`RestaurantPosDatabase` owns configuration. Common connection creation and provider behavior use `shared/TursoDatabase`; Dapper is transitive through that library. Forms contain presentation and navigation, not SQL. Old generic stock-action services were retired; existing `PracticeItem`, `PracticeOperation`, and `AppSettings` rows are neither deleted nor converted. A unique open-table index and a unique payment-per-order constraint protect ownership and idempotency. No cloud or multi-terminal guarantee is made.

## Verification — December 5, 2026

Run the checks with disposable local databases:

```powershell
dotnet build practice-apps/03-RestaurantPos/03-RestaurantPos -c Debug -warnaserror
dotnet build practice-apps/03-RestaurantPos/03-RestaurantPos -c Release -warnaserror
dotnet run --project tooling/RestaurantPosChecks -c Release
```

The integration checks passed for open/resume ownership, integer totals, price snapshots, unavailable items, invalid quantities/notes, kitchen-send idempotency and stale transitions, draft-checkout rejection, insufficient cash, exact change, payment retry, table release, post-payment kitchen visibility, manager gates, audited void, cancellation, injected payment-failure rollback, Rangoon day boundaries, legacy-data preservation, and DI construction of ten separate forms. The rollback fixture creates its trigger through the shared embedded-provider API because the compatibility provider splits trigger SQL statements.

A native UI smoke test in a disposable workspace passed: table selection → two iced teas → kitchen send → total 7.00 → cash 10.00 → change 3.00 → receipt → table available → daily report showing one settled 7.00 sale. Login/menu/settings construction was checked; their complete interactive paths were not exhaustively exercised. A separate HTML smoke check passed table selection, adding/sending, insufficient-cash feedback, change, receipt, table release and daily totals.

For a disposable native preview that never opens the default data file:

```powershell
dotnet run --project tooling/RestaurantPosChecks -c Release -- --ui
```

The preview starts a pre-authenticated demo-manager session with a fixed test clock and deletes its temporary workspace when closed. Do not use this test entry point for real records.

| PRD coverage | Implementation/check |
| --- | --- |
| Open/resume, add, send, void, cancel, pay | `Features/Service/Orders` and RestaurantPosChecks |
| Ticket progress | `Features/Service/Kitchen` and stale-transition checks |
| Menu and permissions | `Features/Catalog/Menu` and manager/waiter checks |
| Daily settled sales | `Features/Reports/Sales` and UTC/Rangoon boundary fixtures |
| Legacy preservation and rollback | Additive RestaurantSchema plus legacy-row and injected-failure checks |

No existing user database was opened during verification. Hosted Turso, production authentication, real payment services and physical printers were not tested. To roll back, retain restaurant history and use the earlier binary or restore a verified backup; never automatically drop the new tables.
