# Vendor & Supplier Procurement System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage suppliers, purchase orders, and goods receipt for procurement.

**In Scope:**
- Supplier master
- Purchase Order creation
- Goods receipt against PO
- Stock update on receipt
- Outstanding PO reports

**Out of Scope:**
- RFQ bidding
- Approval workflows complex

## 2. Target Users

- Purchase officers
- Storekeepers
- Owners

## 3. Core End-User Workflows & Features

- Add suppliers.
- Create PO → send (print).
- Receive goods (partial/full) → update stock.
- View pending POs.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Suppliers (
    SupplierId INTEGER PRIMARY KEY,
    Name TEXT,
    Phone TEXT,
    Address TEXT
);
CREATE TABLE PurchaseOrders (
    POId INTEGER PRIMARY KEY,
    SupplierId INTEGER,
    PODate TEXT,
    Status TEXT, -- Open, Partial, Closed
    Total REAL
);
CREATE TABLE POItems (
    POItemId INTEGER PRIMARY KEY,
    POId INTEGER,
    ProductId INTEGER,
    OrderedQty REAL,
    ReceivedQty REAL,
    UnitPrice REAL
);
CREATE TABLE Products (...);
```

## 5. WinForms UI Screens & Controls

- SupplierForm
- POCreateForm (grid for items)
- GoodsReceiptForm (against PO)
- POStatusReport
- Product stock

## 6. Acceptance Criteria

1. PO created with items.
2. Receipt updates received qty and stock.
3. PO status changes on full receipt.
4. Pending report accurate.
5. Supplier details stored.

---
*End of PRD – Vendor & Supplier Procurement*