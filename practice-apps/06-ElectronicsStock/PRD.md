# Electronics Store Inventory Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track electronics inventory with serial numbers / IMEI where applicable, and process sales with warranty notes.

**In Scope:**
- Product master with brand, model, serial tracking option
- Stock in/out with serials
- Billing with serial assignment
- Basic warranty period tracking
- Reports

**Out of Scope:**
- Service center module
- Online marketplace sync

## 2. Target Users

- Store owners
- Sales staff
- Inventory managers

## 3. Core End-User Workflows & Features

- Add product (e.g., Mobile, TV, Laptop) with serial required flag.
- Stock entry: add serial numbers.
- Sale: select product → assign available serial → bill.
- View serial history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    Name TEXT,
    Brand TEXT,
    Category TEXT,
    Price REAL,
    RequiresSerial INTEGER DEFAULT 0,
    WarrantyMonths INTEGER
);
CREATE TABLE Serials (
    SerialId INTEGER PRIMARY KEY,
    ProductId INTEGER,
    SerialNo TEXT UNIQUE,
    Status TEXT, -- Available, Sold
    PurchaseDate TEXT,
    SaleId INTEGER
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (
    ..., SerialId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- ProductListForm
- SerialEntryForm (DataGridView for bulk serials or TextBox)
- BillingForm (serial ComboBox or search)
- SerialLookupForm
- Reports

## 6. Acceptance Criteria

1. Products can require serials.
2. Sale assigns and marks serial as Sold.
3. Cannot sell unavailable serial.
4. Serial history searchable.
5. Inventory report shows available count.

---
*End of PRD – Electronics Store Inventory Tracker*