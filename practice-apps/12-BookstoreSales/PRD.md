# Bookstore Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage book inventory by ISBN, authors, and process sales.

**In Scope:**
- Book master (ISBN, title, author, publisher, price, stock)
- Billing
- Author/publisher filters
- Sales reports

**Out of Scope:**
- Library lending
- Online catalog

## 2. Target Users

- Bookstore staff
- Owners

## 3. Core End-User Workflows & Features

- Add books by ISBN.
- Search by title/author/ISBN.
- Bill books.
- Stock reports.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Books (
    BookId INTEGER PRIMARY KEY,
    ISBN TEXT UNIQUE,
    Title TEXT NOT NULL,
    Author TEXT,
    Publisher TEXT,
    Price REAL,
    StockQty INTEGER,
    Category TEXT
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (... BookId);
```

## 5. WinForms UI Screens & Controls

- BookListForm (search by multiple fields)
- BookEditForm
- BillingForm
- ReportsForm

## 6. Acceptance Criteria

1. ISBN unique.
2. Search works across fields.
3. Sales reduce stock.
4. Reports by author/category.
5. Billing simple and fast.

---
*End of PRD – Bookstore Management*