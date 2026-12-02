# University Course Registration App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Allow university students (via staff-assisted desktop) or admin staff to register for courses within seat limits and prerequisites (basic).

**In Scope:**
- Course catalog
- Student registration
- Seat availability
- Basic prerequisite check
- Registration confirmation

**Out of Scope:**
- Online self-service portal
- Complex degree audit

## 2. Target Users

- Registration office staff
- Academic advisors
- Students (assisted)

## 3. Core End-User Workflows & Features

- Maintain course list with capacity.
- Student selects courses.
- System checks capacity and basic prerequisites.
- Confirm registration and generate registration slip.
- Drop course (before deadline).

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Courses (
    CourseId INTEGER PRIMARY KEY,
    CourseCode TEXT UNIQUE,
    CourseName TEXT,
    Credits INTEGER,
    Capacity INTEGER,
    Enrolled INTEGER DEFAULT 0,
    Department TEXT
);
CREATE TABLE Prerequisites (
    CourseId INTEGER,
    PrereqCourseId INTEGER
);
CREATE TABLE Students (
    StudentId INTEGER PRIMARY KEY,
    StudentNo TEXT UNIQUE,
    Name TEXT,
    Program TEXT
);
CREATE TABLE Registrations (
    RegId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    CourseId INTEGER,
    Semester TEXT,
    Status TEXT, -- Registered, Dropped
    RegDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- CourseCatalogForm (DataGridView)
- StudentSearchForm
- RegistrationForm (available courses list, add/remove buttons, capacity display)
- ConfirmationForm / Slip preview
- ReportsForm (course-wise enrollment)

## 6. Acceptance Criteria

1. Courses with capacity can be created.
2. Student can register only if seats available.
3. Basic prerequisite blocks registration when not met.
4. Enrolled count updates correctly.
5. Registration slip can be printed.
6. Drop reduces enrolled count.

---
*End of PRD – University Course Registration App*