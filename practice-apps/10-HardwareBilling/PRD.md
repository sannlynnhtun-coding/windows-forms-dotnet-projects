# Hardware Store Billing App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Billing and inventory for hardware stores dealing with pieces, meters, kg etc.

**In Scope:**
- Product with unit of measure
- Decimal qty support
- Billing
- Stock management
- Basic supplier

**Out of Scope:**
- Cutting services tracking

## 2. Target Users

- Counter staff
- Owners

## 3. Core End-User Workflows & Features

- Add products (pipes by meter, screws by pcs).
- Bill with decimal quantities.
- Stock in from purchase.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    Name TEXT,
    Unit TEXT, -- pcs, mtr, kg, box
    Price REAL,
    StockQty REAL
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (
    ..., Qty REAL, UnitPrice REAL
);
CREATE TABLE Purchases (
    PurchaseId INTEGER PRIMARY KEY,
    SupplierName TEXT,
    Date TEXT,
    Total REAL
);
CREATE TABLE PurchaseItems (...);
```

## 5. WinForms UI Screens & Controls

- ProductForm (unit ComboBox)
- BillingForm (qty NumericUpDown with decimals)
- PurchaseEntryForm
- Reports

## 6. Acceptance Criteria

1. Decimal qty handled correctly in stock and billing.
2. Different units supported.
3. Purchase increases stock.
4. Billing works smoothly.
5. Stock report accurate.

---
*End of PRD – Hardware Store Billing*