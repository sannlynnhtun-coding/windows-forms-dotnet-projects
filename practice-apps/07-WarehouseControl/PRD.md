# Dockline Warehouse product requirements

**Project** 07-WarehouseControl · **Platform** .NET 10 Windows Forms · **Status** Approved design implemented · **Date** 6 December 2026

Dockline records what came in, where each SKU is stored, and what left the warehouse. Operators can trace changes from the receiving dock to a storage bin and out on a dispatch order. Managers can reconcile the ledger against a physical count.

[Grok PRD and design brief](https://grok.com/c/b18ef7bd-eeeb-49d7-bf31-60747cf4b578)

## Roles and screens

| Native screen | Storekeeper | Manager |
| --- | --- | --- |
| Login and Home | Sign in locally and see stock, low-stock SKUs, and recent movements | Same as Storekeeper |
| Goods Receipt | Receive a SKU into an active bin, directly or with a PO reference | Same as Storekeeper |
| Transfer | Move units between two bins, including put-away from the dock | Same as Storekeeper |
| Issue | Dispatch stock from a bin with an order reference | Same as Storekeeper |
| Cycle Count | See posted adjustments in history | Post an adjustment with an observed count and reason |
| Stock by Location | Filter balances by SKU or bin | Same as Storekeeper |
| Movement History | Search and filter the posted ledger | Same as Storekeeper |
| Products and Locations | See SKU and location details through operational screens and reports | Add, edit, activate, or deactivate master records |

Keep Login in `Features/Login/SignIn` and Home in `Features/Home/Overview`. Give each operational screen a dedicated Form class. Co-locate each form with its action services and contracts. The browser prototype opens at Overview and uses a role selector to review both roles.

## Workflows

~~~mermaid
flowchart LR
    Login --> Home
    Home --> Receipt[Receive goods]
    Receipt --> Dock[Post stock to a bin or receiving dock]
    Home --> Transfer
    Dock --> Transfer[Put away or transfer stock]
    Home --> Issue[Issue stock for dispatch]
    Home --> Count[Manager records a physical count]
    Home --> Master[Manager maintains products and locations]
    Home --> Reports[View balances and movement history]
    Transfer --> Post[Review and post one movement]
    Issue --> Post
    Count --> Post
    Post --> Reports
~~~

1. **Receive goods.** Choose a SKU and destination, enter a positive whole quantity, and select direct or PO receipt. PO receipt requires a reference. Posting credits only the destination.
2. **Transfer stock.** Choose a SKU, source, and distinct destination. Review both balance changes before posting. Put-away uses the same workflow with the receiving dock as source. Posting debits and credits the same quantity, leaving warehouse-wide stock unchanged.
3. **Issue stock.** Choose a SKU, source, quantity, and order reference. Posting debits stock only from the selected bin.
4. **Cycle count.** A Manager enters the observed quantity and a reason for any difference. The review shows the balance before and after. An unchanged observation needs no adjustment. Recheck the starting balance if it changes before save.
5. **Review inventory.** Search product name or SKU and filter by location. Show positive balances and their total for the current filters. Compare total units across all locations, including the receiving dock, with the SKU’s low-stock threshold. Flag active products at or below the threshold in the overview.
6. **Review movements.** Search reference, reason, SKU, bin, or movement ID. Filter by kind and show newest records first. A transfer appears once with both balance changes.
7. **Maintain records.** Managers edit names, location descriptions, and low-stock thresholds. Product SKUs and location codes are fixed after creation. An active SKU or bin can be deactivated after its on-hand balance reaches zero.

The release covers one warehouse and single-SKU receipt and dispatch entries. Barcode hardware, purchase and sales integrations, reservations, picking waves, and multi-warehouse transfers are outside the release.

## Data and business rules

| Record | Required data |
| --- | --- |
| Product | Unique normalized SKU, name, low-stock threshold in pieces, active state |
| Location | Unique normalized bin code, description, active state |
| Balance | SKU, bin, nonnegative whole number of pieces. One row per SKU and bin |
| Movement | Unique movement ID, unique retry key, kind, SKU and product name snapshot, applicable reference or count reason, operator, UTC timestamp, Yangon business date |
| Balance change | Movement ID, bin, before count, after count. Transfers capture two changes under one movement ID |

- Normalize SKU and bin codes with trim and invariant uppercase. Accept letters, digits, and hyphens, with a leading letter or digit and a maximum of 18 characters. Keep inactive records available for historical display.
- Accept positive whole numbers for receipt, issue, and transfer. A cycle count can be zero. Limit the entered quantity and reorder threshold to 1,000,000 pieces. Store quantities as integers.
- Require active products and locations when posting. Reject a same-bin transfer and reject attempts to debit more than the source bin holds. A reference is required for PO receipt and issue, and optional for direct receipt and transfer.
- Snapshot balances and bin revisions on review. Recheck them at commit and ask the operator to review again if either changed. Apply conditional balance updates and append history in one transaction. Both legs of a transfer must succeed together.
- Keep movement history append-only. Native posting uses a unique operation retry key separate from purchase-order and dispatch references. A replay with the same key and payload returns the original movement. The same key with a different payload fails.
- Keep the database path and connection setup in the WarehouseControl adapter. Call the [shared Turso library](../../shared/TursoDatabase/README.md) from that adapter and feature services. Add tables and preserve `PracticeItem`, `PracticeOperation`, and `AppSettings`.
- Keep the prototype in memory with synthetic records. Use a disposable database for native acceptance tests after approval.

## Acceptance scenarios

Use 6 December 2026 as the prototype and validation business date. The native app uses the current Yangon business date. On a fresh database, Packing Tape (`SEAL-48`) begins with 12 pieces at A-01, 8 at B-04, and zero at RCV-01. Follow the scenarios in order.

| Scenario | Expected result |
| --- | --- |
| Receive 36 at RCV-01 with `PO-1048` | RCV-01 holds 36. Total Packing Tape stock is 56 |
| Transfer 24 from RCV-01 to A-01 | RCV-01 holds 12 and A-01 holds 36. The total remains 56 |
| Attempt a transfer from A-01 to A-01 | Reject it with no balance or history change |
| Issue 9 from A-01 with `SO-2081` | A-01 holds 27 and total stock is 47 |
| Attempt to issue 28 from A-01 | Reject it. A-01 remains at 27 and the total remains 47 |
| Manager counts 25 at A-01 and records a discrepancy reason | Apply −2. A-01 holds 25 and total stock is 45 |
| Search for `SEAL-48` in stock and history | Stock shows A-01 = 25, B-04 = 8, and RCV-01 = 12. History shows four posted movements with both transfer legs |
| Switch to Storekeeper | Receive, Transfer, Issue, Stock, and History are available. Cycle Count and management screens require Manager |
| Try to deactivate a product or location that still holds stock | Reject the change |
| Send two native issues that compete for the last units | Only an issue backed by the available balance succeeds |
| Replay a successful native post with its original operation key | Return the original movement ID and leave balances and history unchanged |

## Interactive prototype

The design uses HTML, Tailwind CSS, and jQuery with a dark green sidebar, warm work surfaces, amber actions, and a warehouse photograph. The preview shows balance changes before posting, and **Reset demo data** restores the starting fixture.

From the repository root, start the preview and open [Dockline Warehouse](http://127.0.0.1:8767/).

~~~powershell
python -m http.server 8767 --bind 127.0.0.1 --directory practice-apps/07-WarehouseControl/prototype
~~~

The [warehouse photograph](prototype/dockline-warehouse.jpg) was generated with OpenAI ImageGen using this prompt.

> Wide realistic editorial photograph of the interior of a modern distribution warehouse, viewed from floor-level down a narrow central aisle toward the rear, industrial dark green painted steel beams with small amber safety details, tall storage shelves with neat kraft cartons and wrapped pallets, cool morning light and steel ceiling, dark moody green neutral color grading, exceptionally realistic, sharp architectural geometry. Composition has the brightest vanishing point and visible racks on right half; left darker for an overlay. No lettering, brand marks, text, vehicles, or people. Professional commercial architecture photograph, wide panorama suited to a dashboard banner.
