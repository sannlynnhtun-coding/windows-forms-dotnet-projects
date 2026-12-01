# Hardware Store Billing App – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Billing and inventory for hardware stores dealing with pieces, bags, meters, and kg.
- **In Scope (MVP)**: Product with unit of measure, whole-unit vs decimal-unit quantity validation, billing, purchase/stock-in.

## 2. Target Users
Counter staff, Owners.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Bill with whole-unit (`bag`) and decimal (`meter`) quantities.
3. Stock-in via purchase entry.

## 4. Turso SQLite Database Tables
`HardwareItem`, `HardwareSale`, `HardwareSaleLine`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `HardwareBillingForm.cs`
- `PurchaseEntryForm.cs`

## 6. Acceptance Criteria
- Fractional quantities rejected for whole-unit items; decimal quantities supported for measured items.
- `dotnet build` passes with 0 warnings and 0 errors.
