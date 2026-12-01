# Pharmacy & Medical Store Management – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Enable pharmacy owners and staff to manage medicine inventory, process sales with expiry and batch awareness (FEFO), and generate compliant bills quickly.
- **In Scope (MVP)**: Medicine/batch master (BatchNo, ExpiryDate, MRP, SalePrice, StockQty), FEFO billing, expiry/low-stock alerts, basic sales and expiry reports, user roles.

## 2. Target Users
Pharmacists / Counter staff, Store owners / Managers, Assistants.

## 3. Core End-User Workflows & Features
1. Login & Dashboard with expiry alerts (30/60/90 days) and low-stock alerts.
2. Medicine & Batch entry.
3. Billing: Search medicine, select non-expired batch (FEFO), complete sale, deduct batch stock atomically.
4. Reports: Daily sales, near-expiry, low-stock.

## 4. Turso SQLite Database Tables
`Users`, `Medicines`, `MedicineBatches`, `PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `PharmacyStockForm.cs` (Billing / Dispensing)
- `MedicineBatchForm.cs` (Batch Inventory)
- `ReportsForm.cs` (Daily Sales & Near-Expiry Reports)

## 6. Acceptance Criteria
- Medicines can be added with multiple batches and expiry dates.
- Expired batches are blocked from dispensing.
- Sale reduces batch stock atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
