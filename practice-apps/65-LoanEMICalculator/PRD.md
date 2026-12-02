# Loan & EMI Calculator with Amortization – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Calculate loan EMIs and generate full amortization schedules, with option to save scenarios.

**In Scope:**
- Loan input (principal, rate, tenure)
- EMI calculation
- Amortization table
- Save and compare scenarios
- Print schedule

**Out of Scope:**
- Actual loan disbursement
- Credit scoring

## 2. Target Users

- Loan officers
- Individuals planning loans
- Financial advisors

## 3. Core End-User Workflows & Features

- Enter loan parameters.
- Calculate EMI.
- Generate month-wise amortization (principal, interest, balance).
- Save scenario.
- Compare multiple loans.
- Export/print schedule.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE LoanScenarios (
    ScenarioId INTEGER PRIMARY KEY,
    ScenarioName TEXT,
    Principal REAL,
    AnnualRate REAL,
    TenureMonths INTEGER,
    EMI REAL,
    CreatedDate TEXT
);
CREATE TABLE Amortization (
    AmortId INTEGER PRIMARY KEY,
    ScenarioId INTEGER,
    MonthNo INTEGER,
    EMI REAL,
    PrincipalComponent REAL,
    InterestComponent REAL,
    Balance REAL
);
```

## 5. WinForms UI Screens & Controls

- LoanInputForm (NumericUpDowns)
- EMIResultForm
- AmortizationGridForm (DataGridView)
- SavedScenariosForm
- CompareForm
- Print preview

## 6. Acceptance Criteria

1. EMI calculated correctly using standard formula.
2. Amortization schedule sums to original principal.
3. Interest and principal components accurate each month.
4. Scenarios saved and reloadable.
5. Schedule printable.
6. Balance reaches zero at end.

---
*End of PRD – Loan & EMI Calculator with Amortization*