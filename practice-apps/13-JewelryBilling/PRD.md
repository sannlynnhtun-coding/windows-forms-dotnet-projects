# Jewelry Shop Billing & Gold Rate App – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Billing system for jewelry with daily gold/silver rates, weight-based pricing, and making charges.
- **In Scope (MVP)**: Daily metal rates entry, jewelry billing, invoice summary.

## 2. Target Users
Jewelers, Counter staff.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Enter daily gold/silver rates.
3. Bill jewelry items atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `JewelryBillingForm.cs`
- `MetalRateForm.cs`

## 6. Acceptance Criteria
- Metal rates and jewelry sales persisted atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
