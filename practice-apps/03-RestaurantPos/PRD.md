# Restaurant Point of Sale (POS) – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Fast table-based or counter POS for restaurants to take orders, manage kitchen tickets, and bill customers efficiently.
- **In Scope (MVP)**: Menu item management, table/counter order taking, bill generation, kitchen display list, daily sales.

## 2. Target Users
Waiters / Cashiers, Restaurant managers, Kitchen staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Open table / counter order, add menu items, send to kitchen.
3. Complete bill and close order.
4. Menu management & Kitchen Display.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `RestaurantPosForm.cs`
- `MenuManagementForm.cs`
- `KitchenDisplayForm.cs`

## 6. Acceptance Criteria
- Orders can be placed and billed atomically.
- Menu items can be added and listed.
- Kitchen display shows recent orders.
- `dotnet build` passes with 0 warnings and 0 errors.
