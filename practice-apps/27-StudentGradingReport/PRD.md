# Student Grading & Report Card Generator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Enter subject marks and automatically generate professional report cards with grades and remarks.

**In Scope:**
- Subject and exam setup
- Mark entry by class
- Grade calculation (configurable boundaries)
- Report card PDF generation
- Class rank optional

**Out of Scope:**
- Continuous assessment complex weighting
- Parent portal

## 2. Target Users

- Class teachers
- Exam cell staff
- Principals

## 3. Core End-User Workflows & Features

- Define subjects and max marks.
- Enter marks for all students in a class for an exam.
- System calculates percentage, grade, and total.
- Generate individual or bulk report cards as PDF.
- View class result summary.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Subjects (SubjectId INTEGER PRIMARY KEY, SubjectName TEXT, MaxMarks INTEGER);
CREATE TABLE Exams (ExamId INTEGER PRIMARY KEY, ExamName TEXT, ClassId INTEGER, ExamDate TEXT);
CREATE TABLE Marks (
    MarkId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    ExamId INTEGER,
    SubjectId INTEGER,
    MarksObtained REAL
);
CREATE TABLE GradeRules (
    Grade TEXT,
    MinPercentage REAL,
    MaxPercentage REAL
);
CREATE TABLE ReportCards ( -- generated snapshots optional
    ReportId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    ExamId INTEGER,
    TotalMarks REAL,
    Percentage REAL,
    Grade TEXT,
    Rank INTEGER
);
```

## 5. WinForms UI Screens & Controls

- MarkEntryForm (class + exam ComboBox, DataGridView of students × subjects)
- GradeSettingsForm
- ReportCardPreviewForm
- PDF Generate button
- ClassResultSummaryForm (DataGridView sorted by percentage)

## 6. Acceptance Criteria

1. Marks entered for all subjects.
2. Percentage and grade calculated correctly per rules.
3. Report card PDF generated with student details, marks, grade.
4. Class summary sorted correctly.
5. Rank assigned if enabled.
6. Data editable before final generation.

---
*End of PRD – Student Grading & Report Card Generator*