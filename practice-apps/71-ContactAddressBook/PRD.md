# Contact & Address Book Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Personal or business contact manager with groups, search, and basic notes.

**In Scope:**
- Contact CRUD
- Groups / categories
- Search and filter
- Birthday reminders basic
- Export simple

**Out of Scope:**
- Sync with phone
- Email client integration

## 2. Target Users

- Individuals
- Small business users
- Sales people

## 3. Core End-User Workflows & Features

- Add contact with multiple fields.
- Assign to groups.
- Search by name, phone, company.
- View upcoming birthdays.
- Edit and delete.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Contacts (
    ContactId INTEGER PRIMARY KEY,
    FirstName TEXT, LastName TEXT,
    Phone TEXT, Email TEXT,
    Company TEXT, Address TEXT,
    Birthday TEXT, Notes TEXT
);
CREATE TABLE Groups (
    GroupId INTEGER PRIMARY KEY,
    GroupName TEXT
);
CREATE TABLE ContactGroups (
    ContactId INTEGER, GroupId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- ContactListForm (search TextBox, DataGridView)
- ContactEditForm
- GroupManagerForm
- BirthdayReminderForm
- Dashboard

## 6. Acceptance Criteria

1. Contacts added with all fields.
2. Groups assignable.
3. Search works across fields.
4. Birthdays listed for current month.
5. Data editable and deletable.
6. Persistence confirmed.

---
*End of PRD – Contact & Address Book Manager*