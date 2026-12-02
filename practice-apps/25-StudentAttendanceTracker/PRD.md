# Student Attendance Tracker (Barcode/RFID) – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Fast student attendance marking using barcode or RFID card scanning at classroom or school gate.

**In Scope:**
- Student card / barcode assignment
- Scan-based attendance (keyboard wedge scanner)
- Manual override
- Daily and monthly attendance reports
- Late marking option

**Out of Scope:**
- Biometric
- SMS alerts

## 2. Target Users

- Class teachers
- Attendance clerks
- Administrators

## 3. Core End-User Workflows & Features

- Assign barcode/ID card number to student.
- Open class attendance session.
- Scan cards → auto mark Present with timestamp.
- Manual mark for absent/late.
- Generate attendance percentage reports.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Students (
    StudentId INTEGER PRIMARY KEY,
    AdmissionNo TEXT,
    Name TEXT,
    ClassId INTEGER,
    Barcode TEXT UNIQUE
);
CREATE TABLE AttendanceSessions (
    SessionId INTEGER PRIMARY KEY,
    ClassId INTEGER,
    SessionDate TEXT,
    StartTime TEXT
);
CREATE TABLE AttendanceLogs (
    LogId INTEGER PRIMARY KEY,
    SessionId INTEGER,
    StudentId INTEGER,
    ScanTime TEXT,
    Status TEXT, -- Present, Late, Absent
    Method TEXT -- Scan, Manual
);
```

## 5. WinForms UI Screens & Controls

- StudentBarcodeAssignForm
- AttendanceScanForm (focused TextBox for scanner, live list of marked students, beep on scan)
- ManualAttendanceForm
- ReportsForm (date range, class filter, percentage)
- Dashboard

**UX:** Auto-focus on barcode box; large display of last scanned student.

## 6. Acceptance Criteria

1. Barcode uniquely assigned to student.
2. Scanning marks student present with timestamp.
3. Duplicate scan in same session ignored or warned.
4. Manual override possible.
5. Reports show correct Present/Absent counts and percentages.
6. Works with standard USB barcode scanner (keyboard wedge).

---
*End of PRD – Student Attendance Tracker*