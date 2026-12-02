# Mobile Shop Inventory & IMEI Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Specialized tracker for mobile phones with IMEI numbers, purchase and sale history.

**In Scope:**
- Phone model master
- IMEI entry and status (Available, Sold, Returned)
- Sale with IMEI assignment
- Customer details for warranty
- IMEI search

**Out of Scope:**
- Repair tracking

## 2. Target Users

- Mobile shop owners
- Sales staff

## 3. Core End-User Workflows & Features

- Add models.
- Stock in with IMEIs.
- Sell phone → capture customer + IMEI.
- Search by IMEI for status.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Models (
    ModelId INTEGER PRIMARY KEY,
    Brand TEXT,
    ModelName TEXT,
    Price REAL
);
CREATE TABLE IMEIs (
    IMEIId INTEGER PRIMARY KEY,
    ModelId INTEGER,
    IMEI TEXT UNIQUE NOT NULL,
    Status TEXT,
    PurchaseDate TEXT,
    SaleId INTEGER,
    CustomerId INTEGER
);
CREATE TABLE Customers (...);
CREATE TABLE Sales (...);
```

## 5. WinForms UI Screens & Controls

- ModelForm
- IMEIEntryForm (bulk paste TextBox)
- BillingForm (IMEI search/select)
- IMEISearchForm
- Reports

## 6. Acceptance Criteria

1. IMEI unique and tracked.
2. Sale links IMEI to customer.
3. Search returns full history.
4. Cannot sell sold IMEI.
5. Stock count by model accurate.

---
*End of PRD – Mobile Shop IMEI Tracker*