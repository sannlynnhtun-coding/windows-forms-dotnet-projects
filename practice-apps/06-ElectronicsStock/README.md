# TechHub Electronics

## Overview

A local inventory and cash checkout app for serialized and bulk electronics stock. Open [06-ElectronicsStock.slnx](06-ElectronicsStock.slnx) and run the WinForms project on Windows with the .NET 10 Desktop Runtime. A fresh local database includes sample products and synthetic device identifiers.

## Workflow

1. Sign in using one of the local practice accounts below.
2. Open **Receive stock**. Choose **Pulse X1** and enter the synthetic IMEI `000000000000014` on a fresh database. The app records the unit and increases the available count from two to three.
3. Open **Checkout**. Assign that IMEI, add one **USB-C Cable**, and take **400.00** in cash. The sale totals **361.00** and returns **39.00** in change.
4. Open **Serial lookup** and search for the IMEI. The result shows the sale receipt, intake and sale history, and the 12-month warranty dates based on the sale's local business date.
5. Open **Reports** to review cash receipts and stock on hand. Managers can add, edit, and deactivate catalog items under **Products**.

Find each form and its services under [Features](06-ElectronicsStock/Features) in Solution Explorer.

| Screen | Feature folder |
| --- | --- |
| Login | [Login/SignIn](06-ElectronicsStock/Features/Login/SignIn) |
| Home | [Home/Overview](06-ElectronicsStock/Features/Home/Overview) |
| Checkout, device assignment, cash payment, and receipt | [Counter/Checkout](06-ElectronicsStock/Features/Counter/Checkout) |
| Receive stock | [Inventory/Intake](06-ElectronicsStock/Features/Inventory/Intake) |
| Serial lookup | [Inventory/SerialLookup](06-ElectronicsStock/Features/Inventory/SerialLookup) |
| Products | [Catalog/Products](06-ElectronicsStock/Features/Catalog/Products) |
| Reports | [Reports/Inventory](06-ElectronicsStock/Features/Reports/Inventory) |

The workspace uses the [shared Turso library](../../shared/TursoDatabase/README.md) through its local database adapter. Existing practice records, serial entry, and Settings are available under **Practice tools**. See the [PRD and prototype](PRD.md) for the design and acceptance scenarios.

## Demo sign-in

| Role | Username | Password |
| --- | --- | --- |
| Manager | `manager` | `manager123` |
| Staff | `staff` | `tech123` |

These accounts are for the local practice app.
