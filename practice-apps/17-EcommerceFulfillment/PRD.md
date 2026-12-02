# E-Commerce Order Fulfillment Desktop App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop tool to manage and fulfill e-commerce orders (manual import or entry).

**In Scope:**
- Order entry/import (CSV simple)
- Order status (Pending, Packed, Shipped)
- Packing list
- Inventory deduction on ship
- Basic tracking

**Out of Scope:**
- Live marketplace API (Amazon, Shopify) – manual for MVP

## 2. Target Users

- Warehouse / fulfillment staff
- E-commerce sellers

## 3. Core End-User Workflows & Features

- Import or enter orders.
- Pick/pack items.
- Mark shipped → reduce stock.
- Print packing slip.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY,
    OrderNo TEXT,
    CustomerName TEXT,
    Address TEXT,
    Status TEXT,
    OrderDate TEXT,
    ShipDate TEXT
);
CREATE TABLE OrderItems (
    ..., ProductId INTEGER, Qty INTEGER, Status TEXT
);
CREATE TABLE Products (... stock);
```

## 5. WinForms UI Screens & Controls

- OrderListForm (status filter, DataGridView)
- OrderDetailForm (items grid, status Buttons)
- PackingSlip preview
- ImportForm (CSV)
- Inventory

## 6. Acceptance Criteria

1. Orders can be entered or imported.
2. Status changes tracked.
3. Shipping deducts stock.
4. Packing slip printable.
5. Order list filterable.

---
*End of PRD – E-Commerce Order Fulfillment*