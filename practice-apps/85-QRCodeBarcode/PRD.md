# QR Code & Barcode Generator/Reader – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Generate QR codes and barcodes from text, and read them from images or camera (if available).

**In Scope:**
- QR code generation
- Barcode generation (Code128 etc.)
- Save as image
- Read from image file
- History of generated codes

**Out of Scope:**
- Live camera advanced
- Complex barcode types

## 2. Target Users

- Shop owners
- Event organizers
- Developers
- General users

## 3. Core End-User Workflows & Features

- Enter text and generate QR/barcode.
- Preview and save image.
- Load image and decode.
- View generation history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE GeneratedCodes (
    CodeId INTEGER PRIMARY KEY,
    Content TEXT,
    CodeType TEXT, -- QR, Barcode
    GeneratedDate TEXT,
    FilePath TEXT
);
```

## 5. WinForms UI Screens & Controls

- GeneratorForm (TextBox input, PictureBox preview, Generate/Save buttons)
- ReaderForm (file browse, result TextBox)
- HistoryForm
- Type selector

## 6. Acceptance Criteria

1. QR code generated and scannable.
2. Barcode generated correctly.
3. Image save works.
4. Decode from saved image succeeds.
5. History recorded.
6. Supports common text lengths.

---
*End of PRD – QR Code & Barcode Generator/Reader*