# Wholesale Distribution Management – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Manage wholesale orders, customer accounts, and invoicing for distributors.
- **In Scope (MVP)**: Product price list, order entry & dispatch, invoice generation, outstanding reports.

## 2. Target Users
Sales executives, Accounts staff, Owners.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Enter wholesale order and dispatch/invoice atomically.
3. View outstanding invoices.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `WholesaleDistributionForm.cs`
- `OutstandingReportForm.cs`

## 6. Acceptance Criteria
- Order dispatch reduces stock and logs invoice atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
