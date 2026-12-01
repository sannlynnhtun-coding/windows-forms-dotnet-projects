# Mobile Shop Inventory & IMEI Tracker – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Specialized tracker for mobile phones with IMEI numbers, purchase, and sale history.
- **In Scope (MVP)**: Phone model & IMEI entry, IMEI sale & status tracking, lookup history.

## 2. Target Users
Mobile shop owners, Sales staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Register incoming IMEIs.
3. Sell IMEI and update status atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `MobileImeiForm.cs`
- `ImeiEntryForm.cs`

## 6. Acceptance Criteria
- IMEI tracked uniquely and sold atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
