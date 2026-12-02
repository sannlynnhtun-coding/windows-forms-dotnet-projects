# Password Manager & Generator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Securely store passwords locally with a master password and generate strong random passwords.

**In Scope (MVP):**
- Master password login
- Add/edit/delete password entries
- Password generator (length, character sets)
- Search entries
- Copy to clipboard
- Basic encryption of stored data

**Out of Scope:**
- Cloud sync
- Browser extension
- Biometric unlock

## 2. Target Users

- Individuals
- Small teams
- Privacy-focused users

## 3. Core End-User Workflows & Features

- Set/enter master password.
- Add site/app credentials.
- Generate strong password.
- Search and copy password.
- Edit or delete entries.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Entries (
    EntryId INTEGER PRIMARY KEY,
    Title TEXT,
    Username TEXT,
    EncryptedPassword TEXT,
    URL TEXT,
    Notes TEXT,
    CreatedDate TEXT
);
-- Master hash stored in Settings table
CREATE TABLE Settings (
    Key TEXT PRIMARY KEY,
    Value TEXT
);
```

## 5. WinForms UI Screens & Controls

- MasterLoginForm (Password TextBox)
- EntryListForm (DataGridView, search)
- EntryEditForm
- PasswordGeneratorForm (NumericUpDown length, CheckBoxes)
- Clipboard copy button

## 6. Acceptance Criteria

1. Master password required to access.
2. Entries saved encrypted.
3. Generator produces passwords meeting criteria.
4. Search works.
5. Copy to clipboard functions.
6. Wrong master password denied.

---
*End of PRD – Password Manager & Generator*