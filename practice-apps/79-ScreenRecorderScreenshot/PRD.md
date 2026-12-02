# Screen Recorder & Screenshot Tool – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Capture screenshots and record screen sessions, with basic annotation and file management.

**In Scope:**
- Full screen or region screenshot
- Screen recording (using available .NET or libraries)
- Save to folder
- Simple annotation (text, arrow)
- History of captures

**Out of Scope:**
- Advanced video editing
- Webcam overlay complex

## 2. Target Users

- Support staff
- Trainers
- Content creators
- General users

## 3. Core End-User Workflows & Features

- Capture screenshot (hotkey or button).
- Select region.
- Annotate lightly.
- Start/stop screen recording.
- Save and view history.
- Open file location.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Captures (
    CaptureId INTEGER PRIMARY KEY,
    FilePath TEXT,
    CaptureType TEXT, -- Screenshot, Recording
    CaptureDate TEXT,
    Notes TEXT
);
```

## 5. WinForms UI Screens & Controls

- MainToolForm (Capture, Record buttons)
- RegionSelector (overlay)
- AnnotationForm (simple drawing)
- HistoryListForm
- Settings (save path, hotkeys)

## 6. Acceptance Criteria

1. Screenshot captured and saved.
2. Region selection works.
3. Recording starts and stops, file playable.
4. History lists captures.
5. Files openable from app.
6. Basic annotation possible.

---
*End of PRD – Screen Recorder & Screenshot Tool*