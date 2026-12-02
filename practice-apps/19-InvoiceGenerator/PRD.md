# Invoice & Receipt PDF Generator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Standalone tool to create professional invoices and receipts, save them, and generate PDF.

**In Scope:**
- Invoice creation with line items
- Customer master
- PDF export (using built-in or free library)
- Invoice numbering
- Basic tax
- History

**Out of Scope:**
- Full accounting
- Email sending (manual)

## 2. Target Users

- Freelancers
- Small business owners
- Shopkeepers needing formal invoices

## 3. Core End-User Workflows & Features

- Select/add customer.
- Add line items (description, qty, rate).
- Calculate totals.
- Generate and save PDF.
- View past invoices.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Customers (...);
CREATE TABLE Invoices (
    InvoiceId INTEGER PRIMARY KEY,
    InvoiceNo TEXT UNIQUE,
    CustomerId INTEGER,
    InvoiceDate TEXT,
    SubTotal REAL,
    Tax REAL,
    Total REAL,
    Notes TEXT
);
CREATE TABLE InvoiceItems (
    ItemId INTEGER PRIMARY KEY,
    InvoiceId INTEGER,
    Description TEXT,
    Qty REAL,
    Rate REAL,
    Amount REAL
);
CREATE TABLE Settings (company details);
```

## 5. WinForms UI Screens & Controls

- InvoiceForm (customer ComboBox, items DataGridView, totals Labels, Button Generate PDF)
- CustomerForm
- InvoiceListForm
- SettingsForm (company logo path, address)

**PDF:** Use iTextSharp, PdfSharp, or HTML + WebBrowser print, or QuestPDF if available in .NET 10.

## 6. Acceptance Criteria

1. Invoice created and numbered sequentially.
2. PDF generated with company details, items, totals.
3. Saved in history and reopenable.
4. Tax calculated correctly.
5. Customer reusable.

---
*End of PRD – Invoice & Receipt PDF Generator*