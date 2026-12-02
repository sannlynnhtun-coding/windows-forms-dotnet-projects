# Personal Expense & Budget Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track personal or household expenses against monthly budgets by category.

**In Scope:**
- Category master
- Expense entry
- Monthly budget setting
- Budget vs actual reports
- Simple charts data

**Out of Scope:**
- Bank sync
- Multi-user sharing

## 2. Target Users

- Individuals
- Household managers
- Freelancers

## 3. Core End-User Workflows & Features

- Create expense categories.
- Set monthly budget per category.
- Add daily expenses.
- View spending vs budget.
- Monthly summary.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Categories (
    CategoryId INTEGER PRIMARY KEY,
    Name TEXT, Type TEXT -- Expense/Income
);
CREATE TABLE Budgets (
    BudgetId INTEGER PRIMARY KEY,
    CategoryId INTEGER,
    MonthYear TEXT,
    BudgetAmount REAL
);
CREATE TABLE Transactions (
    TransId INTEGER PRIMARY KEY,
    CategoryId INTEGER,
    Amount REAL,
    TransDate TEXT,
    Description TEXT,
    Type TEXT
);
```

## 5. WinForms UI Screens & Controls

- CategoryForm
- BudgetSetForm
- ExpenseEntryForm
- BudgetVsActualForm (DataGridView with progress)
- MonthlySummaryForm
- Dashboard

## 6. Acceptance Criteria

1. Categories and budgets defined.
2. Expenses recorded correctly.
3. Budget vs actual calculated accurately.
4. Over-budget categories highlighted.
5. Monthly reports available.
6. Data filterable by date.

---
*End of PRD – Personal Expense & Budget Tracker*