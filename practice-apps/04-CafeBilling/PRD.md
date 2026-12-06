# RoastHouse Café — Counter billing

Version 1.1 · December 6, 2026 · Local practice MVP

The counter design was approved on December 6, 2026.

[Grok PRD and prototype brief](https://grok.com/c/d2f2b75a-7ced-4078-94ef-31f0b90030d0)

## Purpose

Replace generic stock actions with sized café menu items, a counter cart, cash checkout, receipts, daily sales and an owner-confirmed drawer close. Use local demo roles. Baristas can ring up sales and view the dashboard. Owners can also edit prices and availability and close the day.

The MVP uses cash, a zero opening float and zero tax. Table service, kitchen routing, inventory accounting, refunds, discounts, gateways, physical printing and synchronization are outside scope.

## Workflows

| Screen | Behavior |
| --- | --- |
| Login and Dashboard | Enter a demo session. See today's settled total, sale count and top products by units. |
| Counter billing | Search or filter Coffee, Tea and Snacks. Add sized variants, adjust quantities and review total. |
| Cash payment | Enter tender, see change or shortfall, then confirm. Show the receipt and refresh daily sales after commit. |
| Products | Owner edits the price and availability of each size. |
| Day close | Owner compares expected cash against counted cash and confirms the signed difference. A saved close locks new sales for the day. |
| Settings | Preserve the existing store-name preference. Tax is fixed at zero. |

Use the [HTML/Tailwind CSS/jQuery prototype](prototype/index.html) to review the warm oat background, espresso text, plum actions, apricot highlights, size tiles, right-hand cart, and separate native screens. The preview uses a simulated owner session and in-memory demo sales.

## Data and integrity

- Use local Turso through the common class library. Keep configuration in the app adapter, SQL out of forms, and workflow steps in feature services with named Result outcomes.
- Store integer minor units with two-decimal display. A line quantity is 1–1,000, a unit price is 1–100,000,000 minor units, and a checkout has at most 100 distinct variants. Tender and counted cash range from zero to 1,000,000,000,000 minor units.
- Inside the checkout transaction, recheck each variant's availability and displayed price. Show a stale-cart result and require review of refreshed items before payment. Store immutable name, size, price and quantity snapshots.
- Commit a sale and all lines in one transaction. Reject insufficient cash without writes. A unique request ID with the same normalized cart and tender returns the original receipt. A changed payload using that ID is rejected, including after day close.
- Use UTC timestamps and inclusive start/exclusive end time bounds for Asia/Rangoon (UTC+06:30). Only settled sales contribute to reports and expected drawer cash.
- Persist one immutable day-close record per business date with expected, counted, signed difference, operator and UTC timestamp. Read expected cash in the same transaction that records the close. If sales or the date changed after preview, require another review.
- Create separate CafeVariant, CafeSale, CafeSaleLine and CafeDayClose tables. A schema version records one-time demo catalog seeding. December starts with no seeded sales or closes. Preserve legacy PracticeItem, PracticeOperation and AppSettings data. Roll back by returning to the earlier binary with the new tables intact or restoring a verified backup.

## Use cases

```mermaid
flowchart LR
    Barista --> Cart[Build sized-item cart]
    Barista --> Cash[Take cash and issue receipt]
    Barista --> Report[View daily sales]
    Owner --> Cart
    Owner --> Cash
    Owner --> Report
    Owner --> Catalog[Edit prices and availability]
    Owner --> Close[Count and close drawer]
```

```mermaid
flowchart TD
    A[Select variants and quantities] --> B[Review cart and enter cash]
    B --> C{Valid cart, open day and sufficient cash?}
    C -->|No| D[Explain failure and retain cart]
    D --> B
    C -->|Yes| E[Commit sale and snapshot lines]
    E --> F[Receipt and change]
    F --> G[Update daily sales]
    G --> H[Owner reviews drawer and records close]
    H --> I[New sales blocked for that day]
```

## Acceptance

1. Two medium lattes at 450 plus a 250 croissant total 1,150 minor units. Cash 1,000 is rejected. Cash 1,500 returns 350 change and one receipt.
2. A paused or repriced size is rejected at checkout. Later price changes leave earlier receipts intact.
3. Reordered exact retry returns the same receipt. Changed tender or cart with the same request ID fails.
4. Force a sale-line write failure. No sale header or lines remain.
5. The business-day report includes local midnight and excludes the next local midnight.
6. Owner closes with expected 1,150 and counted 1,100 for a −50 variance. A second close and new sales for the same day fail. Exact prior receipt retry succeeds.
7. Baristas cannot change catalog variants or close the day. Legacy stock and settings remain available in the existing database.
8. Build the native solution and check billing, roles and reconciliation with a disposable database.

## Run and verify

From the repository root, build the café's solution and run the runtime checks.

```powershell
dotnet build practice-apps/04-CafeBilling/04-CafeBilling.slnx -c Release
dotnet run --project tooling/CafeBillingChecks -c Release
dotnet run --project tooling/CafeBillingChecks -c Release -- --ui
```

The last command opens the native dashboard as a demo owner. Each run uses a temporary database and removes it when the session exits.
