# Garment & Apparel Shop POS – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: POS for clothing stores handling sizes, colors, and variants with quick billing.
- **In Scope (MVP)**: Style & variant stock, billing with variant selection, sales summary.

## 2. Target Users
Sales staff, Store managers.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Add style/size/color variants.
3. Sell variant and deduct stock atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `GarmentPosForm.cs`
- `VariantStockForm.cs`

## 6. Acceptance Criteria
- Variants tracked separately and deducted atomically on sale.
- `dotnet build` passes with 0 warnings and 0 errors.
