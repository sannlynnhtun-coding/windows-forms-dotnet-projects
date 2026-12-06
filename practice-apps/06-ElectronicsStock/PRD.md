# TechHub Electronics product requirements

**Project** 06-ElectronicsStock · **Platform** .NET 10 Windows Forms · **Status** Approved design implemented · **Date** 6 December 2026

Track electronics inventory by SKU, capture device serials or IMEIs during intake, and assign the exact unit at cash checkout. Staff can look up what happened to a device and confirm the warranty dates from its sale.

[Grok PRD and design brief](https://grok.com/c/856eb9b3-c621-4674-882a-8cbe74c62ad1)

## Roles and screens

| Native screen | Staff | Manager |
| --- | --- | --- |
| Login | Sign in to the local workspace | Sign in to the local workspace |
| Home | View sales, stock, and recent activity | View sales, stock, and recent activity |
| Checkout | Browse and filter the catalog, assign devices, and build a sale | Same as Staff |
| Cash Payment | Confirm tender, change, and receipt | Same as Staff |
| Receive Stock | Enter identifiers or quantities for an active SKU | Same as Staff |
| Serial Lookup | Find unit status, receipt, warranty, and history | Same as Staff |
| Products | Browse the catalog in Checkout | Add, edit, or deactivate products |
| Reports | View stock on hand and cash sales by business date | Same as Staff |

The project keeps Login and Home in `Features/Login/SignIn` and `Features/Home/Overview`. Give each other screen its own Form class and owning feature services. The prototype opens at Checkout and uses a role selector to review both sets of screens. See the [project README](README.md) for the existing native practice app.

## Workflows

```mermaid
flowchart LR
    Login --> Home
    Home --> Receive[Receive stock]
    Receive --> Intake[Validate batch and add units]
    Home --> Checkout
    Checkout --> Assign[Assign available unit or enter quantity]
    Assign --> Payment[Accept cash and confirm change]
    Payment --> Receipt[Commit sale and show receipt]
    Home --> Lookup[Serial lookup]
    Lookup --> History[Show stock, receipt, warranty and history]
    Home --> Products[Maintain products as Manager]
    Home --> Reports
```

1. **Receive stock.** Select an active product. Enter one IMEI or manufacturer serial per line for a tracked SKU, or enter a positive whole quantity for an untracked SKU. Validate the entire batch before saving it. On success, show the number received and the new available count.
2. **Check out.** Select a product from the searchable catalog. Pick an available device for each serialized unit, or set a quantity for an untracked SKU. Show the assigned identifier and line total in the sale summary. Enter cash, show any shortfall or change, then complete the sale and display the receipt.
3. **Look up a device.** Search by identifier type and exact normalized value. Show whether the device is available or sold, its history, and its receipt and warranty dates after sale.
4. **Maintain the catalog.** Managers can add a product, edit its details, or deactivate it. Deactivated products remain visible in reporting and serialized history. Inactive products are unavailable for new intake or sales.
5. **Review reports.** Count available units by SKU and summarize completed cash receipts using the store’s business date.

Refunds, repairs, service-center workflows, customer records, day close, marketplace synchronization, multi-store support, and payment gateways are outside this release.

## Data and business rules

| Record | Requirements |
| --- | --- |
| Product | Unique SKU, name, brand, model, category, unit price, identifier type, warranty months, active state |
| Stock unit | SKU, identifier type and normalized value, intake reference, available or sold state, sale reference when sold |
| Inventory movement | Positive intake or negative sale quantity, SKU, applicable identifier, operator, UTC timestamp, and business date |
| Sale and line | Immutable receipt number, operator, time, tender, change, line SKU/name, unit price, quantity, assigned identifier and warranty dates |

- Use integer minor currency units, whole-number stock quantities, and a zero demo tax rate. Store transaction timestamps in UTC and derive business dates in Asia/Rangoon.
- Trim and uppercase manufacturer serials with invariant casing. Compare normalized serial strings ordinally. Accept IMEIs as exactly 15 ASCII digits after trimming and preserve leading zeros. IMEI validation checks format only.
- Enforce uniqueness within each identifier type across all products and both unit states. Keep the product’s SKU stable and lock its tracking type after inventory or sales activity.
- Each serialized sale line consumes one available unit belonging to the selected SKU. Distinct units of the same SKU can appear on the same sale. Bulk quantities may never drive stock below zero.
- The warranty starts on the local sale date. Add the snapshotted warranty term in calendar months, using the last day when the target month is shorter. Coverage ends the day before the calculated expiry date. A zero-month term carries no warranty.
- At checkout, verify the product is active, the price still matches, and the units or quantities are available. Ask the operator to review a stale cart before accepting payment. Commit the sale, receipt, stock movements, and unit state updates together. Use a unique checkout attempt ID to prevent duplicate receipts on retry and conditional stock updates so only one sale can claim a unit.
- Keep SQL and transaction boundaries in application services and data adapters. Reference [the shared Turso library](../../shared/TursoDatabase/README.md) through the app’s database adapter. Add tables without discarding `PracticeItem`, `PracticeOperation`, or `AppSettings`. Run native validation against a disposable database.

## Acceptance scenarios

Use 6 December 2026 as the fixed prototype and validation business date. The native app derives its business date from the current clock. On a fresh database, Pulse X1 starts with two available IMEIs and costs 349.00. USB-C Cable starts with 16 units and costs 12.00.

| Scenario | Expected result |
| --- | --- |
| Receive the synthetic IMEI `000000000000014` under Pulse X1 | Available count rises to three |
| Submit the same identifier again or include it alongside a new, valid IMEI | Reject the entire batch and leave availability at three |
| Submit an incomplete IMEI | Show a format error and save no entry |
| Assign the new phone and add one USB-C Cable | Sale total is 361.00. Reopening device assignment omits the assigned IMEI |
| Enter 350.00 cash, then 400.00 | 350.00 is short by 11.00. 400.00 yields 39.00 change |
| Confirm the sale and look up the sold IMEI | Receipt TH-001 appears, the unit is sold, and history shows intake and sale. Warranty is active through 5 December 2027 and expires on 6 December 2027 |
| Review the catalog and reports | Two phones and 15 cables remain. The sold identifier cannot be assigned again and the reports show one receipt for 361.00 |
| Switch to Staff | Products maintenance is unavailable. Checkout, intake, lookup, and reports are available |
| Change the catalog price during a draft | Checkout asks the operator to review the new amount before payment |
| Retry a native checkout after commit or race two native attempts for the same IMEI | A retry returns the original receipt. A competing attempt for the sold unit saves no receipt or stock changes |

## Clickable prototype

The preview uses HTML, Tailwind CSS, and jQuery. Sample data resets on refresh or when you select **Reset demo data**. The preview uses CDN-hosted frontend libraries and a local hero image.

From the repository root, start the preview and open [TechHub Electronics](http://127.0.0.1:8766/).

```powershell
python -m http.server 8766 --bind 127.0.0.1 --directory practice-apps/06-ElectronicsStock/prototype
```

The hero image at [prototype/techhub-stock.jpg](prototype/techhub-stock.jpg) was generated with OpenAI ImageGen using this prompt.

> Photorealistic editorial electronics product photograph for a TechHub retail dashboard. Wide landscape, one dark-blue smartphone with restrained cyan light reflection, wireless over-ear graphite headphones and a closed metallic slim laptop on deep midnight-navy tabletop, concentrated to the right-center. Cool studio lighting, sharp realistic glass and brushed-metal textures, clean industrial composition with dark negative space to the left for overlaid UI text. No logos, text, digits, labels, watermarks or people.
