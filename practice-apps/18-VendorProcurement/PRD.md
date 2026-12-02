# Vendor & Supplier Procurement System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: End-user ready desktop application for Vendor & Supplier Procurement System backed by Turso SQLite.

## 2. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `VendorProcurementForm.cs`
- `PurchaseOrderForm.cs`

## 3. Acceptance Criteria
- All workflows commit atomically to Turso SQLite.
- `dotnet build` passes with 0 warnings and 0 errors.
