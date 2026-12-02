# Customer Relationship Management (CRM) – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track leads, customers, interactions, and follow-ups for small sales teams.

**In Scope:**
- Lead / customer master
- Interaction log
- Follow-up reminders
- Status pipeline (Lead → Qualified → Customer)
- Basic reports

**Out of Scope:**
- Email integration
- Marketing automation

## 2. Target Users

- Sales representatives
- Small business owners
- Customer support

## 3. Core End-User Workflows & Features

- Add lead with contact details.
- Log calls, meetings, notes.
- Schedule follow-ups.
- Update pipeline status.
- View today’s follow-ups.
- Customer history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY,
    Name TEXT, Company TEXT, Phone TEXT, Email TEXT,
    Status TEXT, -- Lead, Qualified, Customer
    Source TEXT
);
CREATE TABLE Interactions (
    InteractionId INTEGER PRIMARY KEY,
    CustomerId INTEGER,
    InteractionDate TEXT,
    Type TEXT, -- Call, Meeting, Email
    Notes TEXT,
    NextFollowUp TEXT
);
```

## 5. WinForms UI Screens & Controls

- CustomerListForm (pipeline filter)
- CustomerDetailForm
- InteractionLogForm
- FollowUpDashboard
- Reports

## 6. Acceptance Criteria

1. Leads and customers managed.
2. Interactions logged with history.
3. Follow-up dates tracked and listed.
4. Status pipeline updatable.
5. Search works.
6. Reports by status available.

---
*End of PRD – Customer Relationship Management (CRM)*