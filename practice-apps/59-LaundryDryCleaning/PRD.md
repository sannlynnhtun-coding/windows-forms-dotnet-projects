# Laundry & Dry Cleaning Order Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track laundry and dry cleaning orders from drop-off to pickup with status and billing.

**In Scope:**
- Service and price list
- Order creation with items
- Status tracking (Received, Processing, Ready, Delivered)
- Billing and receipt
- Customer history

**Out of Scope:**
- Machine integration
- Delivery route

## 2. Target Users

- Laundry counter staff
- Owners
- Managers

## 3. Core End-User Workflows & Features

- Define services (wash, dry clean, iron).
- Create order with customer and items.
- Update status through stages.
- Notify ready (list).
- Generate bill on delivery.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Services (
    ServiceId INTEGER PRIMARY KEY,
    Name TEXT, Price REAL
);
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT
);
CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY,
    CustomerId INTEGER,
    OrderDate TEXT,
    DueDate TEXT,
    Status TEXT,
    Total REAL
);
CREATE TABLE OrderItems (
    ItemId INTEGER PRIMARY KEY,
    OrderId INTEGER,
    ServiceId INTEGER,
    Qty INTEGER,
    Price REAL
);
```

## 5. WinForms UI Screens & Controls

- ServiceForm
- OrderEntryForm
- StatusUpdateForm
- ReadyOrdersForm
- BillingForm
- Reports

## 6. Acceptance Criteria

1. Orders created with multiple items.
2. Status updates tracked.
3. Ready list accurate.
4. Bill calculated correctly.
5. Customer history viewable.
6. Due dates manageable.

---
*End of PRD – Laundry & Dry Cleaning Order Tracker*