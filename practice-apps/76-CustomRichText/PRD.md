# Custom Rich-Text Notepad & Code Editor – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** A lightweight desktop notepad with rich text support and basic code editing features, plus note saving to database or files.

**In Scope:**
- Rich text editing (bold, italic, font)
- Plain text / code mode
- Save notes to local DB or file
- Recent files
- Basic find

**Out of Scope:**
- Full IDE features
- Syntax highlighting advanced
- Collaboration

## 2. Target Users

- General users
- Students
- Developers (light use)

## 3. Core End-User Workflows & Features

- Create new note.
- Format text.
- Save and open notes.
- Switch between rich and plain mode.
- Search within note.
- List recent notes.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Notes (
    NoteId INTEGER PRIMARY KEY,
    Title TEXT,
    Content TEXT, -- RTF or plain
    IsRichText INTEGER,
    CreatedDate TEXT,
    ModifiedDate TEXT,
    FilePath TEXT
);
```

## 5. WinForms UI Screens & Controls

- MainEditorForm (RichTextBox or TextBox, ToolStrip for formatting)
- NoteListForm
- FindDialog
- Settings (font default)

## 6. Acceptance Criteria

1. Rich text formatting works and saves.
2. Notes persist in database.
3. Open and edit existing notes.
4. Find text works.
5. Recent list updated.
6. Plain text mode available.

---
*End of PRD – Custom Rich-Text Notepad & Code Editor*