# Teacher Timetable & Class Scheduler – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Create and view weekly class timetables for teachers and classes, detecting basic conflicts.

**In Scope:**
- Period definition
- Subject-teacher assignment
- Timetable grid creation
- Conflict detection (teacher double-booked)
- Print timetable

**Out of Scope:**
- Auto-generation algorithm (manual placement for MVP)
- Room allocation complex

## 2. Target Users

- Academic coordinators
- Timetable in-charge
- Teachers (view)

## 3. Core End-User Workflows & Features

- Define periods and days.
- Assign teachers to subjects/classes.
- Drag or select cells to place period.
- Detect teacher conflicts.
- View teacher-wise or class-wise timetable.
- Print.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Periods (PeriodId INTEGER PRIMARY KEY, PeriodName TEXT, StartTime TEXT, EndTime TEXT);
CREATE TABLE Subjects (SubjectId INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE Teachers (TeacherId INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE Timetable (
    TTId INTEGER PRIMARY KEY,
    ClassId INTEGER,
    DayOfWeek TEXT,
    PeriodId INTEGER,
    SubjectId INTEGER,
    TeacherId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- PeriodMasterForm
- TimetableGridForm (DataGridView or TableLayoutPanel styled as grid, ComboBoxes in cells)
- ConflictCheck button
- TeacherTimetableViewForm
- ClassTimetableViewForm
- Print preview

## 6. Acceptance Criteria

1. Periods and assignments defined.
2. Timetable cells filled for class-day-period.
3. Conflict detected when same teacher in two classes same period.
4. Teacher-wise and class-wise views correct.
5. Timetable printable.
6. Data saved and reloadable.

---
*End of PRD – Teacher Timetable & Class Scheduler*