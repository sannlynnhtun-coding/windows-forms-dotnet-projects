# Employee Payroll & Payslip Generator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Calculate monthly payroll for employees and generate printable payslips with earnings and deductions.

**In Scope (MVP):**
- Employee master (basic salary, allowances)
- Monthly payroll processing
- Deductions (PF, tax simple, advances)
- Payslip generation (PDF/print)
- Payroll summary report

**Out of Scope:**
- Full statutory compliance automation
- Attendance integration complex
- Bank file generation

## 2. Target Users

- HR / Payroll officers
- Accountants
- Small business owners

## 3. Core End-User Workflows & Features

- Add employees with salary structure.
- Process payroll for a month.
- Apply deductions.
- Generate individual payslips.
- View payroll register.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Employees (
    EmpId INTEGER PRIMARY KEY,
    EmpCode TEXT UNIQUE,
    Name TEXT,
    BasicSalary REAL,
    HRA REAL,
    OtherAllowances REAL,
    JoinDate TEXT
);
CREATE TABLE Payroll (
    PayrollId INTEGER PRIMARY KEY,
    EmpId INTEGER,
    MonthYear TEXT,
    Gross REAL,
    Deductions REAL,
    NetPay REAL,
    ProcessedDate TEXT
);
CREATE TABLE Deductions (
    DedId INTEGER PRIMARY KEY,
    PayrollId INTEGER,
    DeductionType TEXT,
    Amount REAL
);
```

## 5. WinForms UI Screens & Controls

- EmployeeMasterForm
- PayrollProcessForm (month select, DataGridView of employees)
- PayslipPreviewForm
- PayrollRegisterForm
- Reports

## 6. Acceptance Criteria

1. Employees added with salary components.
2. Payroll calculated correctly (gross – deductions = net).
3. Payslip generated with all components.
4. Monthly payroll register accurate.
5. Data stored for historical months.
6. Printable payslip available.

---
*End of PRD – Employee Payroll & Payslip Generator*