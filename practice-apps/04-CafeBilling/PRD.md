# Cafe Billing Dashboard – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Lightweight, visually clean billing system for cafes focusing on quick counter sales of beverages and snacks with simple inventory.

**In Scope:**
- Menu with sizes (Small/Medium/Large)
- Quick add buttons
- Basic inventory for ingredients (optional simple)
- Sales dashboard with charts-ready data
- Daily closing

**Out of Scope:**
- Complex recipes
- Table service
- Loyalty cards

## 2. Target Users

- Cafe owners
- Baristas / Counter staff

## 3. Core End-User Workflows & Features

- Dashboard showing today’s sales, popular items.
- Billing: Click category → size buttons → add to cart → pay.
- End-of-day summary and cash reconciliation.
- Product and price management.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Categories (CategoryId, Name); -- Coffee, Tea, Snacks
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    Name TEXT,
    CategoryId INTEGER,
    BasePrice REAL
);
CREATE TABLE ProductSizes (
    SizeId INTEGER PRIMARY KEY,
    ProductId INTEGER,
    SizeName TEXT, -- S/M/L
    Price REAL
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (
    ..., SizeId INTEGER, Qty INTEGER, Price REAL
);
```

## 5. WinForms UI Screens & Controls

- DashboardForm (Labels for totals, DataGridView top items, Button New Sale)
- BillingForm (FlowLayoutPanel of product buttons, size selection Panel, cart DataGridView, payment buttons)
- ProductForm
- DayCloseForm (cash count TextBoxes, expected vs actual)

## 6. Acceptance Criteria

1. Quick sale of sized items works.
2. Dashboard updates after each sale.
3. Day close calculates cash difference.
4. Prices editable by owner.
5. Receipt generated.

---
*End of PRD – Cafe Billing Dashboard*