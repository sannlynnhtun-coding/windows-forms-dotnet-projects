# Helpdesk & IT Support Ticket System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Log, assign, and resolve IT or general support tickets for internal or small service teams.

**In Scope:**
- Ticket creation
- Priority and category
- Assignment to agent
- Status workflow
- Resolution notes
- Reports

**Out of Scope:**
- Email-to-ticket
- SLA automation complex

## 2. Target Users

- Support agents
- IT staff
- Managers

## 3. Core End-User Workflows & Features

- Create ticket with description.
- Assign to agent and set priority.
- Update status (Open, In Progress, Resolved, Closed).
- Add resolution notes.
- View agent workload.
- Ticket history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Tickets (
    TicketId INTEGER PRIMARY KEY,
    TicketNo TEXT UNIQUE,
    Title TEXT,
    Description TEXT,
    Category TEXT,
    Priority TEXT,
    Status TEXT,
    CreatedDate TEXT,
    AssignedTo TEXT,
    ResolvedDate TEXT
);
CREATE TABLE TicketNotes (
    NoteId INTEGER PRIMARY KEY,
    TicketId INTEGER,
    NoteText TEXT,
    NoteDate TEXT,
    AddedBy TEXT
);
```

## 5. WinForms UI Screens & Controls

- TicketCreateForm
- TicketListForm (filters)
- TicketDetailForm (notes, status update)
- AgentDashboard
- Reports

## 6. Acceptance Criteria

1. Tickets created with unique number.
2. Assignment and priority set.
3. Status workflow enforced basically.
4. Notes added to history.
5. Filters and search work.
6. Resolution tracked.

---
*End of PRD – Helpdesk & IT Support Ticket System*