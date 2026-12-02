# Batch File Renamer & Folder Organizer – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Batch rename files using patterns and organize folders with rules, with operation history.

**In Scope:**
- Select folder
- Rename patterns (prefix, suffix, numbering, replace)
- Preview changes
- Execute rename
- Simple organize (by extension or date)
- Undo log

**Out of Scope:**
- Advanced regex full
- Cloud folders

## 2. Target Users

- Power users
- Photographers
- Developers
- Office staff

## 3. Core End-User Workflows & Features

- Browse and select files.
- Define rename rule.
- Preview new names.
- Apply rename.
- Organize into subfolders.
- View operation history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE RenameOperations (
    OpId INTEGER PRIMARY KEY,
    OperationDate TEXT,
    FolderPath TEXT,
    RuleDescription TEXT,
    FilesAffected INTEGER
);
CREATE TABLE RenameLog (
    LogId INTEGER PRIMARY KEY,
    OpId INTEGER,
    OldName TEXT,
    NewName TEXT
);
```

## 5. WinForms UI Screens & Controls

- FolderBrowser + FileList (ListView)
- RuleBuilderForm (TextBoxes for pattern)
- PreviewGrid
- Execute button
- HistoryForm

## 6. Acceptance Criteria

1. Files listed from selected folder.
2. Preview shows correct new names.
3. Rename executed safely.
4. Log saved for undo reference.
5. Organize by extension works.
6. No data loss on cancel.

---
*End of PRD – Batch File Renamer & Folder Organizer*