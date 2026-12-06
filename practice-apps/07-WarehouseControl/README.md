# Warehouse Stock Control System

## Overview

A local WinForms practice workspace for Warehouse Stock Control System. The current app uses sample records to demonstrate its workflow. Open [07-WarehouseControl.slnx](07-WarehouseControl.slnx) and run the WinForms project on Windows with the .NET 10 Desktop Runtime.

## Workflow

1. Sign in using one of the local practice accounts below.
2. Review the Home dashboard. From Home, use `Stock Issue & Dispatch`, `Inbound Goods Receipt`. Use Settings to update the local practice preferences.

In Solution Explorer, open [Features → Login → SignIn](07-WarehouseControl/Features/Login/SignIn) for the form and sign-in workflow. Open [Features → Home → Overview](07-WarehouseControl/Features/Home/Overview) for the dashboard and its load workflow. See the [PRD](PRD.md) for the project scope.

## Dockline design preview

The [PRD](PRD.md#interactive-prototype) includes the preview command. In the [browser prototype](prototype/index.html), start with **Receive goods**, transfer the goods from the dock to a storage bin, then issue units and reconcile the balance with **Cycle count**.

## Demo sign-in

| Role | Username | Password |
| --- | --- | --- |
| Manager | `manager` | `manager123` |
| Storekeeper | `keeper` | `wms123` |

These accounts are for the local practice app.
