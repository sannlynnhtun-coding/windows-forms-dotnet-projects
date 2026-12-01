# Bakery Shop Management System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Manage bakery production, inventory of finished goods, and daily counter sales.
- **In Scope (MVP)**: Finished product catalog, daily production entry, counter billing/POS, daily sales & production summary.

## 2. Target Users
Bakery owners, Counter staff, Production staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard (today's sales, orders, finished goods).
2. Record daily production (increases stock).
3. Counter billing / sales (decreases stock atomically).

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `BakeryShopForm.cs`
- `ProductionEntryForm.cs`

## 6. Acceptance Criteria
- Production entry increases product stock.
- Sales decrease stock atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
