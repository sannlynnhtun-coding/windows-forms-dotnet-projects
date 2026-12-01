# Electronics Store Inventory Tracker – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Track electronics inventory with serial numbers and process sales with warranty tracking.
- **In Scope (MVP)**: Product master, serial number entry, billing with serial assignment, inventory summary.

## 2. Target Users
Store owners, Sales staff, Inventory managers.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Add products and serial numbers.
3. Sell unit and mark serial sold atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `ElectronicsStockForm.cs`
- `SerialEntryForm.cs`

## 6. Acceptance Criteria
- Serials tracked and deducted atomically on sale.
- `dotnet build` passes with 0 warnings and 0 errors.
