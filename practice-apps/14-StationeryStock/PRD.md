# Stationery Store Inventory System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Simple inventory and billing for stationery items (pens, notebooks, etc.) with low-stock alerts.
- **In Scope (MVP)**: Product catalog, stock issue/billing, low-stock reorder alerts.

## 2. Target Users
Shop owners, Staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Issue stationery stock atomically without overdrawing.
3. Review low-stock items.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `StationeryStockForm.cs`
- `StockAlertForm.cs`

## 6. Acceptance Criteria
- Issues cannot overdraw stock; low-stock items highlighted.
- `dotnet build` passes with 0 warnings and 0 errors.
