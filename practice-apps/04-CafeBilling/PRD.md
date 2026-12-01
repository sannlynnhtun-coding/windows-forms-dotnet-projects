# Cafe Billing Dashboard – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Lightweight, visually clean billing system for cafes focusing on quick counter sales of beverages and snacks.
- **In Scope (MVP)**: Menu with sizes, quick counter billing, sales dashboard, end-of-day cash reconciliation.

## 2. Target Users
Cafe owners, Baristas / Counter staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard (today's sales, orders).
2. Quick counter billing.
3. End-of-day cash reconciliation.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `CafeBillingForm.cs`
- `DayCloseForm.cs`

## 6. Acceptance Criteria
- Quick sale of cafe items works atomically.
- Dashboard updates after each sale.
- Day close calculates cash difference.
- `dotnet build` passes with 0 warnings and 0 errors.
