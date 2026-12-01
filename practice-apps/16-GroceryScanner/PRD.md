# Grocery Store Barcode Scanner App – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Barcode-focused POS for grocery stores emphasizing speed of scanning.
- **In Scope (MVP)**: Product with barcode, fast scan billing, inventory, daily summary.

## 2. Target Users
Cashiers, Managers.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Manage barcode catalog.
3. Scan/select item and complete sale atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `GroceryScannerForm.cs`
- `BarcodeCatalogForm.cs`

## 6. Acceptance Criteria
- Barcode scan/selection deducts stock atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
