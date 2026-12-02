# Real Estate Property Listing Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage property listings (sale/rent), inquiries, and basic client follow-up for real estate agents.

**In Scope:**
- Property master with photos path
- Listing status
- Inquiry recording
- Client master
- Search and reports

**Out of Scope:**
- Online portal sync
- Document management complex

## 2. Target Users

- Real estate agents
- Agency owners
- Listing staff

## 3. Core End-User Workflows & Features

- Add property with details and price.
- Record client inquiries.
- Update listing status (Available, Under Offer, Sold/Rented).
- Search properties by location, type, price.
- Follow-up notes.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Properties (
    PropertyId INTEGER PRIMARY KEY,
    Title TEXT,
    Type TEXT, -- Apartment, House, Plot
    Purpose TEXT, -- Sale, Rent
    Location TEXT,
    Price REAL,
    AreaSqFt REAL,
    Status TEXT,
    Description TEXT,
    PhotoPath TEXT
);
CREATE TABLE Clients (
    ClientId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, Email TEXT
);
CREATE TABLE Inquiries (
    InquiryId INTEGER PRIMARY KEY,
    PropertyId INTEGER,
    ClientId INTEGER,
    InquiryDate TEXT,
    Notes TEXT,
    FollowUpDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- PropertyListForm (search filters)
- PropertyEditForm
- InquiryForm
- ClientForm
- FollowUpForm
- Reports

## 6. Acceptance Criteria

1. Properties listed with key details.
2. Inquiries recorded against properties.
3. Status updates correctly.
4. Search by multiple criteria works.
5. Follow-up dates trackable.
6. Reports by status and type available.

---
*End of PRD – Real Estate Property Listing Manager*