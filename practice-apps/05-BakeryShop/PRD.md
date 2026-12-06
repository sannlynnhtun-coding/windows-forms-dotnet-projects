# GoldenCrust Bakery

Version 1.1 · December 6, 2026 · Design approved

[Grok PRD and prototype brief](https://grok.com/c/23148fc8-4085-41ec-8ef8-67a51484eafe) · [Interactive prototype](prototype/index.html)

## Purpose and scope

Support a single bakery counter and production team. Staff record bakes, sell finished goods for cash, capture waste and manual ingredient movements, and review the day’s activity. The owner maintains the finished-goods catalog and reconciles the drawer.

The local practice release uses one cash tender, zero tax, and zero starting float. Online ordering, multiple locations, recipe-based deductions, costing, returns, automatic expiry, and payment gateway integration are outside this release.

## Roles and screens

Both demo roles can record production, cash sales, waste, and ingredient movements. The Owner can also maintain the catalog and close the drawer. The web preview starts in the Owner demo and includes a role switcher. WinForms retains the demo sign-in and uses a dedicated form for each screen.

| Screen | Behavior |
| --- | --- |
| Overview | Show today’s settled sales, receipt count, baked units, waste units, low stock and recent activity. |
| Counter | Search and filter available products. Show unit price, on-hand quantity and sold-out states. Adjust quantities in the right-hand sale summary. |
| Cash payment | Display cash due, tender, change or shortfall. After commit, show receipt ID, line snapshots and payment totals. |
| Production | Select a catalog product and record a positive whole number of units. Show on-hand stock and the day’s production entries. |
| Stock & waste | Show finished goods with shelf-life notes and ingredients with their base units. Record waste with a reason, or record manual material intake or usage. |
| Products | Owner adds or edits name, category, price, shelf-life note, and availability. A new product starts at zero stock. |
| Reports | Show the current business day’s production, sales, waste, material movements and recorded close. Staff can read the ledger for the day. |
| Day close | Owner compares expected cash against counted cash, reviews the signed difference and confirms the close. A saved close locks new sales for the date. |

The approved prototype is the design reference for WinForms. Cream surfaces, forest green actions and harvest accents distinguish workspace navigation, available stock and locked payment states. The preview uses HTML, Tailwind CSS and jQuery, with in-memory demo data.

## Stock, cash and audit rules

- Count finished goods in whole units. Each ingredient uses a fixed unit of grams or millilitres. Shelf life is a reference note for staff. Production adds finished goods and ingredient intake adds ingredients. Sales, waste and ingredient usage subtract from the applicable balance. Reject deductions above the available balance.
- Treat production as a finished-goods entry. Ingredient usage is a separate manual movement. Both operations remain available after the drawer closes.
- Store monetary amounts as integer minor units and display two decimal places. Compute due from cart quantities and prices validated by the checkout service. Reject insufficient tender. Compare submitted stock, availability and price with current data, refresh a stale cart, and require a fresh payment review.
- Commit a sale header, lines and finished-stock deductions together. Commit each production, waste or ingredient movement and its balance update together. Preserve the names, units, prices and quantities used at the time. Ledger records include the actor, business date and UTC timestamp.
- Use a unique request ID and normalized payload for each submitted movement or checkout. An exact retry returns the saved result, including after day close. A different payload using the same ID fails. Use database constraints and transactions to prevent negative balances and duplicate writes.
- Use Asia/Rangoon (UTC+06:30) business dates and half-open UTC bounds for daily totals. Expected drawer cash is settled sales for the date. A close stores expected cash, counted cash, counted minus expected, operator and UTC timestamp. Recalculate expected cash inside the transaction and require a new confirmation when the preview is stale. Enforce one close per business date. Repeat of the identical close returns the existing result.

```mermaid
flowchart LR
    Baker --> Operations["Bake, sell, record waste and ingredient movements"]
    Owner --> Operations
    Owner --> Catalog["Maintain product catalog"]
    Owner --> Close["Reconcile cash and close drawer"]
    Operations --> Reports["Review daily activity"]
    Close --> Reports
```

```mermaid
flowchart TD
    Cart["Select products and enter cash"] --> Check{"Open drawer, sufficient stock and valid payment?"}
    Check -->|No| Review["Show the issue and keep the sale available for review"]
    Review --> Cart
    Check -->|Yes| Receipt["Save the sale and deduct stock in one transaction"]
    Receipt --> Count["Owner enters and confirms counted cash"]
    Count --> Totals{"Does expected cash still match the preview?"}
    Totals -->|No| Count
    Totals -->|Yes| Locked["Save the close and lock new sales for the date"]
```

## Native application and data

- In Solution Explorer, expand **Features → Login → SignIn** for [LoginForm](05-BakeryShop/Features/Login/SignIn/LoginForm.cs) and the sign-in workflow. Expand **Features → Home → Overview** for [DashboardForm](05-BakeryShop/Features/Home/Overview/DashboardForm.cs) and its **ShowOverview** workflow.
- Keep the existing app-specific local database configuration and use the shared [TursoDatabase class library](../../shared/TursoDatabase/TursoDatabase.csproj). Forms call feature services. The database adapter owns connection configuration. Feature services or their database tasks own business SQL and transactions.
- Install additive bakery tables for products, ingredients, stock movements, sale headers and lines, and day close records. Seed the demo catalog and opening quantities only with a new demo fixture, without sales or closes. Keep existing `PracticeItem`, `PracticeOperation`, and `AppSettings` data. Legacy stock and sample operations require an explicit mapping before inclusion in bakery totals.
- Apply the WinForms design after approval. Verify the app’s own solution, run service checks against a disposable database, then exercise the native sale and close screens.

## Prototype acceptance walkthrough

| Step | Expected result |
| --- | --- |
| Start the demo | 8 sourdough loaves at 5.50, 12 butter croissants at 3.25, 8,000 g bread flour, open drawer and no receipts. |
| Record 6 sourdough loaves in Production | 14 loaves on hand and a production entry for 6. |
| Add 2 sourdough loaves and 1 croissant in Counter | 14.25 due. Tender of 14.00 shows a 0.25 shortfall and disables checkout. Tender of 20.00 yields 5.75 change and one receipt. Stock becomes 12 loaves and 11 croissants. |
| Record 1 wasted loaf with a reason | 11 loaves remain. A waste quantity above available stock is rejected. |
| Record 1,250 g flour usage | 6,750 g flour remains. Reports list the sale, bake, waste and ingredient movement. |
| Enter 14.00 counted cash and confirm Day close | Expected cash is 14.25. The drawer saves a −0.25 difference and disables new sales. |
| Switch to Baker demo | Products and Day close are unavailable. Production and stock movements remain available after close. |

The native service checks also cover stock races, atomic rollback after an injected write failure, exact and changed retries, stale close previews, local midnight boundaries, and legacy data retention.

## WinForms verification

```powershell
dotnet build practice-apps/05-BakeryShop/05-BakeryShop.slnx -c Release
dotnet run --project tooling/BakeryShopChecks -c Release
dotnet run --project tooling/BakeryShopChecks -c Release -- --ui
```

The last command opens a disposable GoldenCrust session as the demo owner with the prototype's opening stock. The program removes its temporary database when the session exits.

## Preview

Run from the repository root and open [the local preview](http://127.0.0.1:8765/).

```powershell
python -m http.server 8765 --bind 127.0.0.1 --directory practice-apps/05-BakeryShop/prototype
```

The preview loads Tailwind CSS, jQuery and fonts from CDNs. Reset demo data restores the opening fixture in the current tab.

The [bakery photograph](prototype/bakery-counter.jpg) was made with the built-in image generator.

> Photorealistic natural editorial product photograph for a GoldenCrust bakery counter prototype. Wide landscape 3:2 composition showing rustic scored sourdough loaves and two glossy butter croissants on a cream linen and worn dark walnut bakery counter. Crumb and flour detail, gently diffused warm afternoon window light and a deep muted forest-green background, cozy and restrained artisanal food magazine aesthetic. Compose the focal loaves toward the middle-right, suitable for a wide horizontal crop through the center. Clean food styling. No words, lettering, branding, collage, frames, or people.
