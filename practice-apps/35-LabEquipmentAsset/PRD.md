# Lab Equipment & Asset Checkout System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track laboratory or departmental equipment checkout and return by students or staff.

**In Scope:**
- Asset / equipment master
- Checkout to user
- Due date and return
- Overdue alerts
- Availability status

**Out of Scope:**
- Maintenance scheduling complex
- Calibration tracking

## 2. Target Users

- Lab technicians
- Faculty
- Students (assisted)

## 3. Core End-User Workflows & Features

- Add equipment with unique asset tag.
- Checkout to student/staff with due date.
- Return equipment.
- View available and checked-out items.
- Overdue report.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Equipment (
    EquipId INTEGER PRIMARY KEY,
    AssetTag TEXT UNIQUE,
    Name TEXT,
    Category TEXT,
    Status TEXT, -- Available, CheckedOut, Maintenance
    Location TEXT
);
CREATE TABLE Checkouts (
    CheckoutId INTEGER PRIMARY KEY,
    EquipId INTEGER,
    UserId INTEGER, -- Student or Staff
    UserName TEXT,
    CheckoutDate TEXT,
    DueDate TEXT,
    ReturnDate TEXT,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- EquipmentMasterForm
- CheckoutForm (equipment search, user entry, due date)
- ReturnForm
- AvailableEquipmentForm
- OverdueReportForm
- Dashboard

## 6. Acceptance Criteria

1. Equipment added with unique tag.
2. Checkout changes status to CheckedOut.
3. Cannot checkout already checked-out item.
4. Return sets status back to Available.
5. Overdue list accurate based on due date.
6. History of checkouts maintained.

---
*End of PRD – Lab Equipment & Asset Checkout System*