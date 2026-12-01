# Warehouse Stock Control System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Control warehouse stock with locations, inbound receipts, and outbound issues.
- **In Scope (MVP)**: Product & bin master, goods receipt, stock issue/dispatch, transaction log.

## 2. Target Users
Warehouse managers, Storekeepers, Dispatch staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Receive goods into warehouse.
3. Issue/dispatch stock atomically without overdrawing.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `WarehouseControlForm.cs`
- `GoodsReceiptForm.cs`

## 6. Acceptance Criteria
- Stock increases on receipt and decreases on issue atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
