# School Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Provide a single desktop system for small-to-medium schools to manage students, classes, basic attendance, fees overview, and teacher records in one place.

**In Scope (MVP):**
- Student master (admission details)
- Class / Section management
- Teacher master
- Basic attendance marking
- Fee structure overview and collection summary
- Simple reports (student list, class strength)

**Out of Scope:**
- Full online portal
- Complex timetable generation
- Payroll
- Parent mobile app

## 2. Target Users

- School administrators
- Class teachers
- Principals / Office staff

## 3. Core End-User Workflows & Features

- Add academic year, classes, and sections.
- Admit student and assign to class/section.
- Mark daily attendance by class.
- Record fee payments (summary level).
- View class-wise student lists and attendance percentage.
- Dashboard with total students, today’s attendance, pending fees summary.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE AcademicYears (YearId INTEGER PRIMARY KEY, YearName TEXT, IsActive INTEGER);
CREATE TABLE Classes (ClassId INTEGER PRIMARY KEY, ClassName TEXT, YearId INTEGER);
CREATE TABLE Sections (SectionId INTEGER PRIMARY KEY, ClassId INTEGER, SectionName TEXT);
CREATE TABLE Students (
    StudentId INTEGER PRIMARY KEY,
    AdmissionNo TEXT UNIQUE,
    FirstName TEXT, LastName TEXT,
    DOB TEXT, Gender TEXT,
    ClassId INTEGER, SectionId INTEGER,
    ParentName TEXT, Phone TEXT,
    Address TEXT, AdmissionDate TEXT, IsActive INTEGER DEFAULT 1
);
CREATE TABLE Teachers (
    TeacherId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, Subject TEXT, IsActive INTEGER
);
CREATE TABLE Attendance (
    AttId INTEGER PRIMARY KEY,
    StudentId INTEGER, AttDate TEXT, Status TEXT, -- Present/Absent
    ClassId INTEGER
);
CREATE TABLE FeePayments (
    PaymentId INTEGER PRIMARY KEY,
    StudentId INTEGER, Amount REAL, PaymentDate TEXT, Remarks TEXT
);
```

## 5. WinForms UI Screens & Controls

- LoginForm + MainDashboard (stats Labels, navigation buttons)
- StudentListForm (DataGridView, search, filter by class)
- StudentAdmissionForm (TextBoxes, ComboBoxes for class/section)
- ClassSectionForm
- AttendanceMarkingForm (class ComboBox, date picker, DataGridView with Present/Absent checkboxes)
- FeeSummaryForm
- TeacherForm
- ReportsForm

## 6. Acceptance Criteria

1. Students can be admitted and assigned to class/section.
2. Attendance can be marked for a class on a given date and saved.
3. Attendance percentage calculable per student.
4. Fee payments recorded against students.
5. Class-wise student list report generates correctly.
6. Data persists and is searchable.
7. Basic role separation (Admin vs Teacher view).

---
*End of PRD – School Management System*