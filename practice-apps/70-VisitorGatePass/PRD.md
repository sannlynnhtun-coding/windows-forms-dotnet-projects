# Visitor Gate Pass & Security Log – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Issue visitor gate passes and maintain entry/exit security logs for offices or buildings.

**In Scope:**
- Visitor registration
- Gate pass generation
- Check-in and check-out
- Host notification basic
- Daily visitor log

**Out of Scope:**
- Biometric
- Badge printing hardware complex

## 2. Target Users

- Security guards
- Receptionists
- Administrators

## 3. Core End-User Workflows & Features

- Register visitor with purpose and host.
- Issue gate pass number.
- Record entry time.
- Record exit time.
- Search past visitors.
- Daily report.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Visitors (
    VisitorId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, Company TEXT,
    IDProof TEXT, PhotoPath TEXT
);
CREATE TABLE Visits (
    VisitId INTEGER PRIMARY KEY,
    VisitorId INTEGER,
    HostName TEXT,
    Purpose TEXT,
    GatePassNo TEXT UNIQUE,
    EntryTime TEXT,
    ExitTime TEXT,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- VisitorRegistrationForm
- GatePassForm
- CheckInOutForm
- DailyLogForm (DataGridView)
- SearchForm
- Reports

## 6. Acceptance Criteria

1. Visitors registered.
2. Unique gate pass issued.
3. Entry and exit times recorded.
4. Currently inside visitors listed.
5. Daily log accurate.
6. Search by name or pass number works.

---
*End of PRD – Visitor Gate Pass & Security Log*