# Wholesale Distribution Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage wholesale orders, customer accounts, and invoicing for distributors.

**In Scope:**
- Customer master with credit limit basic
- Product price lists (customer-specific optional simple)
- Order entry
- Invoice generation
- Payment recording
- Outstanding reports

**Out of Scope:**
- Route planning
- Complex credit control

## 2. Target Users

- Sales executives
- Accounts staff
- Owners

## 3. Core End-User Workflows & Features

- Create customer.
- Enter sales order → convert to invoice.
- Record partial/full payments.
- View customer outstanding.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY,
    Name TEXT,
    Phone TEXT,
    Address TEXT,
    CreditLimit REAL,
    Balance REAL DEFAULT 0
);
CREATE TABLE Products (... price, stock);
CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY,
    CustomerId INTEGER,
    OrderDate TEXT,
    Status TEXT -- Draft, Invoiced
);
CREATE TABLE OrderItems (...);
CREATE TABLE Invoices (
    InvoiceId INTEGER PRIMARY KEY,
    OrderId INTEGER,
    InvoiceDate TEXT,
    Total REAL,
    PaidAmount REAL,
    Status TEXT
);
CREATE TABLE Payments (
    PaymentId INTEGER PRIMARY KEY,
    CustomerId INTEGER,
    InvoiceId INTEGER,
    Amount REAL,
    PaymentDate TEXT,
    Method TEXT
);
```

## 5. WinForms UI Screens & Controls

- CustomerForm
- OrderEntryForm (customer ComboBox, product grid)
- InvoiceForm
- PaymentForm
- OutstandingReport (DataGridView)
- Dashboard

## 6. Acceptance Criteria

1. Order can be converted to invoice.
2. Payment reduces customer balance / invoice outstanding.
3. Outstanding report accurate.
4. Stock reduced on invoice.
5. Credit limit warning (soft) on order.

---
*End of PRD – Wholesale Distribution Management*