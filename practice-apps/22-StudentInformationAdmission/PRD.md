# Student Information & Admission System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Streamline student admissions and maintain a clean digital student information system (SIS) for schools or colleges.

**In Scope:**
- Online/offline admission form capture
- Document checklist
- Admission status workflow (Applied → Approved → Enrolled)
- Student profile with photo path
- Search and reports

**Out of Scope:**
- Full payment gateway
- Document OCR

## 2. Target Users

- Admission office staff
- Administrators
- Data entry operators

## 3. Core End-User Workflows & Features

- Enter new admission application.
- Track required documents.
- Approve or reject application.
- Convert approved application to enrolled student.
- Search students by name, admission number, or status.
- Generate admission reports.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Applications (
    AppId INTEGER PRIMARY KEY,
    AppNo TEXT UNIQUE,
    FirstName TEXT, LastName TEXT,
    DOB TEXT, Gender TEXT,
    AppliedClass TEXT,
    ParentName TEXT, Phone TEXT, Email TEXT,
    Address TEXT,
    Status TEXT, -- Applied, Approved, Rejected, Enrolled
    AppliedDate TEXT,
    PhotoPath TEXT
);
CREATE TABLE Documents (
    DocId INTEGER PRIMARY KEY,
    AppId INTEGER,
    DocName TEXT,
    IsSubmitted INTEGER DEFAULT 0
);
CREATE TABLE Students ( -- created on enrollment
    StudentId INTEGER PRIMARY KEY,
    AppId INTEGER,
    AdmissionNo TEXT UNIQUE,
    ...
);
```

## 5. WinForms UI Screens & Controls

- ApplicationEntryForm (multi-section form)
- ApplicationListForm (DataGridView with status filter)
- DocumentChecklistForm
- ApprovalForm
- StudentProfileForm
- SearchForm
- ReportsForm

## 6. Acceptance Criteria

1. New application can be created with all basic details.
2. Document checklist can be updated.
3. Status changes are tracked.
4. Approved application converts to student record with unique admission number.
5. Search returns correct results.
6. Admission report by status and class works.

---
*End of PRD – Student Information & Admission System*