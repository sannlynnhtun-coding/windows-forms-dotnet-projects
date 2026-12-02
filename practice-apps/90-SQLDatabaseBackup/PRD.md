# SQL Database Backup & Restore Utility – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Backup and restore Turso/SQLite databases with scheduling options and verification.

**In Scope:**
- Manual backup of SQLite file
- Restore from backup
- Backup history
- Simple schedule reminder
- Compression optional

**Out of Scope:**
- Remote Turso cloud backup advanced
- Incremental complex

## 2. Target Users

- Developers
- DB administrators
- App owners using the stack

## 3. Core End-User Workflows & Features

- Select database file.
- Create timestamped backup.
- List backups.
- Restore selected backup.
- Verify integrity basic.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE BackupLog (
    BackupId INTEGER PRIMARY KEY,
    OriginalPath TEXT,
    BackupPath TEXT,
    BackupDate TEXT,
    FileSize INTEGER,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- MainForm (file browse, Backup/Restore buttons)
- BackupListForm (DataGridView)
- Progress bar
- Settings (backup folder)

## 6. Acceptance Criteria

1. Backup creates copy of DB file.
2. Restore replaces or recovers correctly.
3. Log records all operations.
4. Backup list viewable.
5. File size and date accurate.
6. Handles locked DB gracefully.

---
*End of PRD – SQL Database Backup & Restore Utility*