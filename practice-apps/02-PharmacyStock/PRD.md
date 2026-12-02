# Pharmacy & Medical Store Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Enable pharmacy owners and staff to manage medicine inventory, process sales with expiry and batch awareness, and generate compliant bills quickly.

**In Scope (MVP):**
- Medicine/product master with batch, expiry date, MRP
- Billing with batch selection (FEFO preferred)
- Stock and expiry alerts
- Customer and prescription optional notes
- Basic sales and stock reports
- User roles

**Out of Scope:**
- Drug schedule (H, H1) legal compliance automation
- Doctor prescription verification
- Insurance claims
- Multi-store sync

## 2. Target Users

- Pharmacists / Counter staff (billing)
- Store owners / Managers (inventory, reports)
- Assistants (stock entry)

## 3. Core End-User Workflows & Features

- Login and role-based dashboard with expiry alerts (next 30/60/90 days).
- Product entry: Name, Generic Name, Manufacturer, Batch No, Expiry, MRP, Sale Price, Stock, Rack location.
- Billing: Search medicine → select batch → add to bill → payment → print.
- Stock adjustment and purchase entry (simple).
- Reports: Sales, near-expiry, low-stock, batch-wise stock.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Users (... same as supermarket ...);

CREATE TABLE Medicines (
    MedicineId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    GenericName TEXT,
    Manufacturer TEXT,
    Category TEXT, -- Tablet, Syrup, Injection etc.
    IsActive INTEGER DEFAULT 1
);

CREATE TABLE MedicineBatches (
    BatchId INTEGER PRIMARY KEY AUTOINCREMENT,
    MedicineId INTEGER NOT NULL,
    BatchNo TEXT NOT NULL,
    ExpiryDate TEXT NOT NULL, -- YYYY-MM-DD
    MRP REAL,
    SalePrice REAL,
    StockQty INTEGER DEFAULT 0,
    PurchasePrice REAL,
    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
);

CREATE TABLE Customers (...);

CREATE TABLE Sales (...);

CREATE TABLE SaleItems (
    SaleItemId INTEGER PRIMARY KEY,
    SaleId INTEGER,
    BatchId INTEGER,
    Qty INTEGER,
    UnitPrice REAL,
    LineTotal REAL,
    FOREIGN KEY (BatchId) REFERENCES MedicineBatches(BatchId)
);

CREATE TABLE Settings (...);
```

## 5. WinForms UI Screens & Controls

- LoginForm
- Dashboard (alerts for expiry/low stock in DataGridView or ListView)
- MedicineMasterForm (DataGridView + search)
- BatchEntryForm (expiry DateTimePicker, stock NumericUpDown)
- BillingForm (search TextBox, batch ComboBox/DataGridView selection, bill grid)
- ReportsForm (filters for expiry range)
- Settings & User forms

**Special:** Billing grid shows Batch No and Expiry. Color-code near-expiry rows.

## 6. Acceptance Criteria

1. Medicines can be added with multiple batches.
2. Billing prefers earlier expiry batch (or allows manual selection).
3. Sale reduces correct batch stock.
4. Expiry report lists batches expiring within selected days.
5. Receipt shows batch and expiry for each item.
6. Low stock and expiry alerts visible on dashboard.
7. Data integrity maintained after multiple sales and restarts.

---
*End of PRD – Pharmacy & Medical Store Management*