# Dockline Warehouse

## Overview

A local WinForms app for receiving, transferring, dispatching, and counting stock by SKU and bin. Open [07-WarehouseControl.slnx](07-WarehouseControl.slnx) with Visual Studio and run the project on Windows with .NET 10. A fresh local database includes sample products and bin balances.

## Workflow

1. Sign in as Manager to try the complete flow. The Storekeeper account can receive, transfer, issue, and view stock and history.
2. In **Receive goods**, receive 36 pieces of Packing Tape (`SEAL-48`) into `RCV-01` with purchase order reference `PO-1048`.
3. In **Transfer stock**, put away 24 pieces from `RCV-01` to `A-01`. The warehouse total stays at 56 pieces.
4. In **Issue stock**, dispatch 9 pieces from `A-01` with order reference `SO-2081`. The bin now holds 27 pieces.
5. In **Cycle count**, enter 25 pieces at `A-01` and a reason for the discrepancy. The warehouse total is now 45 pieces. **Stock by location** shows 25 at `A-01`, 8 at `B-04`, and 12 at `RCV-01`. **Movement history** shows the four postings and both legs of the transfer.

## Solution Explorer

| Screen | Feature folder |
| --- | --- |
| Login | [Login/SignIn](07-WarehouseControl/Features/Login/SignIn) |
| Home | [Home/Overview](07-WarehouseControl/Features/Home/Overview) |
| Receive goods | [Stock/Receiving](07-WarehouseControl/Features/Stock/Receiving) |
| Transfer stock | [Stock/Transfer](07-WarehouseControl/Features/Stock/Transfer) |
| Issue stock | [Stock/Dispatch](07-WarehouseControl/Features/Stock/Dispatch) |
| Cycle count | [Stock/CycleCount](07-WarehouseControl/Features/Stock/CycleCount) |
| Stock by location and movement history | [Reports](07-WarehouseControl/Features/Reports) |
| Products and locations | [Catalog](07-WarehouseControl/Features/Catalog) |

~~~mermaid
flowchart LR
    Form[Movement form] --> Service[Owning feature service]
    Service --> Ledger[Warehouse ledger]
    Ledger --> Transaction[Warehouse database adapter]
    Transaction --> Turso[Shared Turso library]
~~~

The [shared Turso library](../../shared/TursoDatabase/README.md) supplies the connection and command binding. **Practice tools** still opens the original practice forms and Settings. The Dockline ledger uses additive tables alongside the original practice records.

## Dockline design preview

The [PRD](PRD.md) has the workflow diagram, acceptance scenarios, and command for running the [approved browser prototype](prototype/index.html).

## Demo sign-in

| Role | Username | Password |
| --- | --- | --- |
| Manager | `manager` | `manager123` |
| Storekeeper | `keeper` | `wms123` |

These accounts are for the local practice app.
