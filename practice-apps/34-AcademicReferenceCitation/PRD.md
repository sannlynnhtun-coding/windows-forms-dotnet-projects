# Academic Reference & Citation Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Personal or departmental desktop tool to store academic references (books, papers) and generate formatted citations.

**In Scope:**
- Reference entry (author, title, year, journal, DOI etc.)
- Categories / tags
- Search
- Citation generation in common styles (APA, MLA basic)
- Export list

**Out of Scope:**
- Full Zotero-like browser plugin
- PDF annotation

## 2. Target Users

- Students
- Researchers
- Faculty

## 3. Core End-User Workflows & Features

- Add reference with bibliographic fields.
- Tag or categorize.
- Search by author/title/keyword.
- Generate citation in selected style.
- Export bibliography.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE References (
    RefId INTEGER PRIMARY KEY,
    Type TEXT, -- Book, Journal, Website
    Authors TEXT,
    Title TEXT,
    Year INTEGER,
    Journal TEXT,
    Volume TEXT, Issue TEXT, Pages TEXT,
    Publisher TEXT,
    DOI TEXT,
    URL TEXT,
    Notes TEXT
);
CREATE TABLE Tags (
    TagId INTEGER PRIMARY KEY,
    TagName TEXT
);
CREATE TABLE RefTags (
    RefId INTEGER, TagId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- ReferenceListForm (search TextBox, DataGridView)
- ReferenceEditForm (fields according to type)
- CitationPreviewForm (style ComboBox, generated text)
- TagManagerForm
- ExportForm

## 6. Acceptance Criteria

1. References can be added with key fields.
2. Search works across title and authors.
3. Citation generated in at least APA and MLA style correctly.
4. Tags assignable and filterable.
5. Bibliography list exportable (text or simple).
6. Data persisted.

---
*End of PRD – Academic Reference & Citation Manager*