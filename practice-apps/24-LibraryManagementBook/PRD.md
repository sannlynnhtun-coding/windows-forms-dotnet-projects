# Library Management & Book Issue System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage library books, members, issue/return, and fine calculation for school or college libraries.

**In Scope:**
- Book catalog (ISBN, title, author, copies)
- Member registration (students/staff)
- Issue and return with due dates
- Fine calculation
- Availability search

**Out of Scope:**
- Digital library / e-books
- RFID integration (manual or barcode)

## 2. Target Users

- Librarians
- Library assistants
- Members (assisted)

## 3. Core End-User Workflows & Features

- Add books and copies.
- Register members.
- Issue book (check availability, set due date).
- Return book (calculate fine if late).
- Search books by title/author/ISBN.
- Overdue report.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Books (
    BookId INTEGER PRIMARY KEY,
    ISBN TEXT,
    Title TEXT,
    Author TEXT,
    Publisher TEXT,
    TotalCopies INTEGER,
    AvailableCopies INTEGER
);
CREATE TABLE Members (
    MemberId INTEGER PRIMARY KEY,
    MemberNo TEXT UNIQUE,
    Name TEXT,
    Type TEXT, -- Student/Staff
    Phone TEXT
);
CREATE TABLE Issues (
    IssueId INTEGER PRIMARY KEY,
    BookId INTEGER,
    MemberId INTEGER,
    IssueDate TEXT,
    DueDate TEXT,
    ReturnDate TEXT,
    FineAmount REAL DEFAULT 0,
    Status TEXT -- Issued, Returned
);
```

## 5. WinForms UI Screens & Controls

- BookCatalogForm
- MemberForm
- IssueForm (book search, member search, due date)
- ReturnForm (fine calculation Label)
- SearchForm
- OverdueReportForm
- Dashboard (issued books count)

## 6. Acceptance Criteria

1. Books can be added and available copies tracked.
2. Issue reduces available copies; return increases them.
3. Fine calculated correctly based on days late.
4. Cannot issue if no copies available.
5. Overdue list accurate.
6. Search works by multiple fields.

---
*End of PRD – Library Management & Book Issue System*