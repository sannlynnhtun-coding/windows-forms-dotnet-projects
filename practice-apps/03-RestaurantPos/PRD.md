# Bistro POS — Restaurant Point of Sale

Version 1.1 · December 5, 2026 · Local practice MVP

Source: [PRD written in Grok](https://grok.com/c/451386fe-ac28-4b38-ba53-53830d5604e2). The generated draft was reviewed against the project; its destructive rollback suggestion is not adopted. The owner approved the HTML/Tailwind/jQuery design in `prototype/index.html` on December 5, 2026.

## Purpose

Replace generic stock operations with table/counter orders, available menu items and notes, kitchen tickets, cash checkout, receipts, table release and daily settled sales. Managers maintain menu availability and void draft items with a reason. This is a single-machine local practice app; existing demo login is a role switch, not production security.

Out of scope: real card processing, split bills, refunds, printing hardware, online ordering, recipe/stock costing, loyalty, tax configuration, cloud sync and multi-terminal operation. Tax is zero. Use integer minor currency units and two-decimal display without assuming a currency or jurisdiction.

## Role and state rules

- Waiter: open/resume orders, add items, send kitchen tickets, cash checkout, view sales.
- Kitchen workflow: view sent/preparing/ready items and advance one state at a time.
- Manager: staff actions plus menu maintenance and draft void with a reason. Services check the session role; requests cannot grant a role.
- Order: Open → Paid or Cancelled. Cancel only an empty/all-voided order. Preserve history.
- Line: Draft → Sent → Preparing → Ready → Served. Manager may void Draft only. Sent lines cannot be edited or voided.
- One open order per table, enforced by a unique partial index. An occupied table resumes its order; counter orders are independent.
- Positive quantity ≤1,000; price 1–100,000,000 minor units; name ≤100 characters; note/reason ≤200. Checked integer totals; cash ≤1,000,000,000,000 minor units.
- Snapshot item name and price when adding a line. Later menu changes do not change historical orders.
- Kitchen send moves only Draft lines and is idempotent. No draft lines is a successful no-op.
- Checkout requires a non-voided line and no Draft lines. Insufficient cash causes no writes. Payment and Paid transition commit together; availability is derived from open orders. One payment per order; retry returns the existing receipt.
- Kitchen progress may continue after payment. Persist UTC; reports use Asia/Rangoon UTC+06:30 inclusive start/exclusive end boundaries and settled payments only.

## Screens and approved design

Ivory background, dark ink text, deep green primary actions, terracotta accents, readable Segoe UI, generous spacing and touch-sized controls. Native forms approximate the approved prototype; they do not embed a browser.

| Form | Responsibility |
| --- | --- |
| LoginForm / DashboardForm / SettingsForm | Existing demo session, navigation, settings |
| TableLayoutForm | Table status, open/resume, counter orders, cancel empty order |
| RestaurantPosForm | Order menu/search/category, quantity/notes, line states, totals, send, void and billing |
| BillingForm | Due, cash, change, confirm and receipt |
| KitchenDisplayForm | Pending queue and next-state action |
| MenuManagementForm | Manager-only creation/edit and availability |
| ReportsForm | Selected Rangoon day, settled receipt list and totals |

Keep distinct screens in distinct Form classes, with clear empty/error states, refresh after writes and confirmations for void/cancel. No SQL in forms.

## Workflow diagrams

```mermaid
flowchart LR
    Waiter --> Open[Open or resume order]
    Waiter --> Add[Add items and notes]
    Waiter --> Send[Send new items]
    Waiter --> Pay[Cash payment and receipt]
    Kitchen --> Advance[Advance ticket state]
    Manager --> Menu[Maintain menu]
    Manager --> Void[Void draft with reason]
    Waiter --> Report[View settled sales]
```

```mermaid
flowchart TD
    A[Select table or counter] --> B[Open or resume]
    B --> C[Add available items]
    C --> D[Send draft lines]
    D --> E[Kitchen progress]
    D --> F[Review bill]
    F --> G{Cash sufficient?}
    G -->|No| H[Explain shortfall; no writes]
    H --> F
    G -->|Yes| I[Transaction: payment and Paid order]
    I --> J[Receipt and table available]
    I -->|Failure| K[Rollback; order remains open]
```

## Data and compatibility

Additive schema version RestaurantSchemaVersion: RestaurantTable, RestaurantMenu, RestaurantOrder, RestaurantLine, RestaurantPayment and RestaurantVoid. Exact SQL lives in Shared/Database/RestaurantSchema.cs. Use keys, status/positive-value checks, unique open-table ownership, unique order-payment ownership and kitchen/order/payment indexes. Category is required text in this MVP.

Retain PracticeItem, PracticeOperation and AppSettings data. Do not infer restaurant records from generic stock. Seed demo menu/tables once, only on initial restaurant schema creation, in the migration transaction. Do not repopulate later-empty tables. Initialization runs only on explicit application launch or disposable checks, never by editing the owner's database.

Back up valuable files with the app closed. Roll back to the earlier binary while leaving new tables intact, or restore a verified backup. Never drop history automatically.

## Architecture

Thin forms call injected feature services. Each write workflow validates input, opens a transaction, checks business rules, persists and commits, inspecting named Results and returning on failure. Supporting task files live inside each action's Tasks folder. Reuse Shared.Result<T>; safe diagnostics go to Trace. Unexpected storage failures are logged and surfaced safely at the UI boundary. App config stays in RestaurantPosDatabase; common connections and commands use shared/TursoDatabase. No second Result framework, reflection dispatch or duplicated parameter builders.

## Acceptance and verification

1. Opening T1 twice returns the same active order. Other tables/counter orders are independent.
2. Add 2 ×4,500 +1 ×2,000 minor: total 11,000. Send twice: two lines, not four. A later addition sends only that new line.
3. Paused menu items cannot be newly added. Existing price snapshots remain unchanged.
4. Invalid IDs, quantities, lengths and kitchen transitions fail without writes.
5. Cash 10,000 on total 11,000: order stays open, no payment. Cash 15,000: change 4,000, one payment, table released. Retry returns the same receipt.
6. Waiter cannot edit menu or void. Manager void requires a reason, allows Draft only, and writes an atomic audit record.
7. Forced payment SQL failure rolls back payment and status together.
8. Reports include local 00:00 and exclude next-day 00:00; open/cancelled orders and legacy operation logs do not contribute.
9. Reopening preserves restaurant and legacy data. Cancel empty/all-voided order without deleting history.
10. Separate forms and registrations construct. Test prototype interactions independently of native UI. Record actual build, integration and UI checks in README.md; hosted services and real hardware are outside local verification.
