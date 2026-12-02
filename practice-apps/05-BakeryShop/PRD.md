# Bakery Shop Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage bakery production, inventory of raw materials and finished goods, and daily sales.

**In Scope:**
- Finished product catalog (cakes, breads, pastries)
- Simple production entry (produced qty)
- Billing / POS
- Basic raw material stock (flour, sugar etc.)
- Daily sales and production reports

**Out of Scope:**
- Recipe costing engine
- Online orders
- Multi-location

## 2. Target Users

- Bakery owners
- Counter staff
- Production staff

## 3. Core End-User Workflows & Features

- Add products with shelf life notes.
- Record daily production (increases stock).
- Sell products (decreases stock).
- Track raw materials consumption (manual entry for MVP).
- Reports: Sales, production, wastage.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    Name TEXT,
    Category TEXT, -- Bread, Cake, Pastry
    Price REAL,
    StockQty REAL,
    ShelfLifeDays INTEGER
);
CREATE TABLE RawMaterials (
    MaterialId INTEGER PRIMARY KEY,
    Name TEXT,
    Unit TEXT,
    StockQty REAL
);
CREATE TABLE Production (
    ProdId INTEGER PRIMARY KEY,
    ProductId INTEGER,
    Qty REAL,
    ProdDate TEXT,
    UserId INTEGER
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (...);
```

## 5. WinForms UI Screens & Controls

- Dashboard (today production & sales)
- ProductForm
- ProductionEntryForm (product ComboBox, qty)
- BillingForm
- RawMaterialForm
- ReportsForm

## 6. Acceptance Criteria

1. Production entry increases product stock.
2. Sales decrease stock.
3. Can record raw material stock.
4. Daily production report shows quantities.
5. Billing works for bakery items.

---
*End of PRD – Bakery Shop Management*