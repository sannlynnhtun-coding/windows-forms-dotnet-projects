# Basic Image Editor & Paint App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Simple paint and image editing tool for drawing, basic edits, and saving projects.

**In Scope:**
- Canvas drawing (pen, shapes, fill)
- Open and save images
- Basic tools (crop, resize, color adjust simple)
- Undo
- Project save optional to DB metadata

**Out of Scope:**
- Layers advanced
- Filters professional

## 2. Target Users

- Students
- Casual users
- Quick mockup creators

## 3. Core End-User Workflows & Features

- New canvas or open image.
- Draw with tools.
- Apply basic edits.
- Save image.
- Undo actions.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Projects (
    ProjectId INTEGER PRIMARY KEY,
    ProjectName TEXT,
    FilePath TEXT,
    LastModified TEXT,
    Width INTEGER,
    Height INTEGER
);
```

## 5. WinForms UI Screens & Controls

- MainCanvasForm (PictureBox or custom control, ToolStrip tools)
- ColorDialog
- Tool options panel
- File menu (New, Open, Save)
- Undo button

## 6. Acceptance Criteria

1. Drawing tools work on canvas.
2. Images open and save correctly.
3. Basic shapes and pen functional.
4. Undo available.
5. Projects listable if saved.
6. No crashes on common operations.

---
*End of PRD – Basic Image Editor & Paint App*