# Unit, Currency & Timezone Converter – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Convert units (length, weight, temperature), currencies (with manual or static rates), and timezones.

**In Scope:**
- Unit conversions
- Currency conversion with editable rates
- Timezone converter
- Favorite conversions
- History

**Out of Scope:**
- Live API rates (manual for MVP)
- Complex scientific units

## 2. Target Users

- Travelers
- Students
- General users

## 3. Core End-User Workflows & Features

- Select conversion type.
- Enter value and convert.
- Update currency rates.
- Convert time between zones.
- Save favorites.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE CurrencyRates (
    RateId INTEGER PRIMARY KEY,
    CurrencyCode TEXT,
    RateToUSD REAL,
    LastUpdated TEXT
);
CREATE TABLE ConversionHistory (
    HistId INTEGER PRIMARY KEY,
    Type TEXT,
    InputValue REAL,
    FromUnit TEXT,
    ToUnit TEXT,
    Result REAL,
    ConvDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- ConverterForm (ComboBoxes for units, TextBoxes, Convert button)
- RateManagerForm
- TimezoneForm
- HistoryForm
- Favorites

## 6. Acceptance Criteria

1. Unit conversions accurate (e.g., km to miles).
2. Currency uses stored rates.
3. Timezone conversion correct.
4. History saved.
5. Rates editable.
6. UI clear and fast.

---
*End of PRD – Unit, Currency & Timezone Converter*