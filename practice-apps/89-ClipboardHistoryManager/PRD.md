# Clipboard History Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Capture and manage clipboard history for text (and basic images), allowing quick reuse.

**In Scope:**
- Monitor clipboard
- Store text history
- Search history
- Paste selected item
- Pin favorites
- Clear history

**Out of Scope:**
- Image OCR
- Sync across devices

## 2. Target Users

- Power users
- Developers
- Writers
- Office workers

## 3. Core End-User Workflows & Features

- Automatically capture copied text.
- View history list.
- Search and select to copy back.
- Pin important items.
- Set max history size.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE ClipboardItems (
    ItemId INTEGER PRIMARY KEY,
    Content TEXT,
    CaptureTime TEXT,
    IsPinned INTEGER DEFAULT 0,
    ContentType TEXT -- Text
);
```

## 5. WinForms UI Screens & Controls

- HistoryForm (ListBox or DataGridView, search TextBox)
- Pin button
- Settings (max items)
- System tray icon
- Hotkey to open

## 6. Acceptance Criteria

1. Copied text captured automatically.
2. History searchable.
3. Selecting item copies it back to clipboard.
4. Pinned items retained.
5. Old items pruned by limit.
6. App runs in background.

---
*End of PRD – Clipboard History Manager*