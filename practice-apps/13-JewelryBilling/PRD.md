# Jewelry Shop Billing & Gold Rate App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Billing system for jewelry with daily gold/silver rates, weight-based pricing, and making charges.

**In Scope:**
- Daily metal rates entry
- Item master (gold, silver, diamond simple)
- Billing: weight × rate + making + tax
- Customer details
- Invoice with rate snapshot

**Out of Scope:**
- Stone valuation complex
- Hallmarking tracking

## 2. Target Users

- Jewelers
- Counter staff

## 3. Core End-User Workflows & Features

- Enter today’s gold rate (22K, 24K).
- Create bill: select metal → enter weight → auto calculate.
- Add making charges, wastage %.
- Generate detailed invoice.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE MetalRates (
    RateId INTEGER PRIMARY KEY,
    RateDate TEXT,
    Metal TEXT, -- Gold22, Gold24, Silver
    RatePerGram REAL
);
CREATE TABLE Customers (...);
CREATE TABLE Sales (
    SaleId INTEGER PRIMARY KEY,
    ..., RateSnapshot TEXT -- JSON or notes
);
CREATE TABLE SaleItems (
    ..., Metal TEXT, Weight REAL, Rate REAL, MakingCharge REAL, LineTotal REAL
);
```

## 5. WinForms UI Screens & Controls

- RateEntryForm (daily rates)
- BillingForm (metal ComboBox, weight NumericUpDown, rate Label auto, making TextBox)
- CustomerForm
- Invoice preview
- Reports

## 6. Acceptance Criteria

1. Rates entered and used in calculation.
2. Weight-based total correct (weight * rate + making).
3. Invoice shows rate used.
4. Historical rates stored.
5. Billing flow fast for counter.

---
*End of PRD – Jewelry Shop Billing*