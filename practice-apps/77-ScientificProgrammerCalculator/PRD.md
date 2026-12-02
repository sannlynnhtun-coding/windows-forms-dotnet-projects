# Scientific & Programmer Calculator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop calculator supporting scientific functions and programmer modes (hex, binary, etc.) with history.

**In Scope:**
- Basic arithmetic
- Scientific functions (sin, cos, log, power)
- Programmer mode (base conversion)
- Calculation history
- Memory functions

**Out of Scope:**
- Graphing
- Equation solver advanced

## 2. Target Users

- Students
- Engineers
- Programmers

## 3. Core End-User Workflows & Features

- Perform calculations.
- Switch modes.
- View and reuse history.
- Memory store/recall.
- Clear and error handling.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE CalcHistory (
    HistoryId INTEGER PRIMARY KEY,
    Expression TEXT,
    Result TEXT,
    CalcDate TEXT,
    Mode TEXT
);
```

## 5. WinForms UI Screens & Controls

- CalculatorForm (button grid, display TextBox)
- Mode selector (Radio or Combo)
- HistoryListForm
- Memory buttons

## 6. Acceptance Criteria

1. Basic and scientific operations correct.
2. Base conversions accurate.
3. History saved and reloadable.
4. Memory functions work.
5. Error handling for divide by zero etc.
6. UI responsive.

---
*End of PRD – Scientific & Programmer Calculator*