# Document & File Archiving System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Catalog and archive documents/files with metadata, tags, and search for offices or personal use.

**In Scope:**
- Document metadata entry
- File path or attachment reference
- Tags and categories
- Search
- Version notes basic

**Out of Scope:**
- Full-text OCR
- Cloud storage sync

## 2. Target Users

- Office administrators
- Archivists
- Individuals

## 3. Core End-User Workflows & Features

- Add document record with title, date, category.
- Attach or link file path.
- Tag documents.
- Search by metadata or tags.
- View history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Documents (
    DocId INTEGER PRIMARY KEY,
    Title TEXT,
    Category TEXT,
    DocDate TEXT,
    FilePath TEXT,
    Description TEXT,
    AddedDate TEXT
);
CREATE TABLE Tags (
    TagId INTEGER PRIMARY KEY,
    TagName TEXT
);
CREATE TABLE DocTags (
    DocId INTEGER, TagId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- DocumentListForm (search)
- DocumentEntryForm (file browse button)
- TagManagerForm
- SearchForm
- Preview notes

## 6. Acceptance Criteria

1. Documents cataloged with metadata.
2. File paths stored and openable.
3. Tags assignable and searchable.
4. Search returns correct results.
5. Categories filterable.
6. Data persistent.

---
*End of PRD – Document & File Archiving System*