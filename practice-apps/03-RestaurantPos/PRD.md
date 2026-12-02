# Restaurant Point of Sale (POS) – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Fast table-based or counter POS for restaurants to take orders, manage kitchen tickets, and bill customers efficiently.

**In Scope:**
- Menu item management (categories: Starter, Main, Beverage etc.)
- Table management (open/close tables)
- Order taking with modifiers (basic notes)
- Bill generation, split optional (simple)
- Kitchen order print or display list
- Daily sales

**Out of Scope:**
- Online ordering integration
- Advanced recipe costing
- Multi-kitchen routing
- Loyalty

## 2. Target Users

- Waiters / Cashiers
- Restaurant managers
- Kitchen staff (view orders)

## 3. Core End-User Workflows & Features

- Open table → add items from category buttons or search → send to kitchen → generate bill → payment → close table.
- Counter sale (no table).
- Void item with reason (Manager).
- Reports: Item-wise sales, table turnover.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE MenuCategories (CategoryId, Name);
CREATE TABLE MenuItems (
    ItemId INTEGER PRIMARY KEY,
    Name TEXT,
    CategoryId INTEGER,
    Price REAL,
    IsAvailable INTEGER DEFAULT 1
);
CREATE TABLE Tables (
    TableId INTEGER PRIMARY KEY,
    TableNo TEXT,
    Status TEXT, -- Free, Occupied
    CurrentOrderId INTEGER
);
CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY,
    TableId INTEGER,
    OrderDate TEXT,
    Status TEXT, -- Open, Billed, Closed
    SubTotal REAL, Tax REAL, GrandTotal REAL,
    UserId INTEGER
);
CREATE TABLE OrderItems (
    OrderItemId INTEGER PRIMARY KEY,
    OrderId INTEGER,
    ItemId INTEGER,
    Qty INTEGER,
    Price REAL,
    Notes TEXT,
    KitchenStatus TEXT -- Pending, Served
);
```

## 5. WinForms UI Screens & Controls

- TableLayoutForm (buttons or grid of tables with color status)
- OrderForm (category FlowLayoutPanel with buttons, order DataGridView, notes TextBox)
- BillingForm (totals, payment)
- MenuManagementForm
- KitchenDisplayForm (list of pending items – simple DataGridView or ListBox)
- Reports

**UX:** Large touch-friendly buttons for menu items. Keyboard support for counter.

## 6. Acceptance Criteria

1. Can open a table and add multiple items.
2. Order items appear in kitchen list.
3. Billing calculates correctly and closes table.
4. Menu items can be marked unavailable.
5. Daily sales report accurate.
6. Multiple tables can be open simultaneously.

---
*End of PRD – Restaurant POS*