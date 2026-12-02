# Accounting Ledger & Bookkeeping App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Simple double-entry bookkeeping for small businesses with chart of accounts and basic reports.

**In Scope:**
- Chart of accounts
- Journal entries
- Ledger view
- Trial balance
- Profit & Loss simple

**Out of Scope:**
- Full GST/tax filing
- Inventory integration
- Multi-company advanced

## 2. Target Users

- Small business owners
- Bookkeepers
- Accountants

## 3. Core End-User Workflows & Features

- Create accounts (assets, liabilities, income, expense).
- Enter journal vouchers (debit = credit).
- View ledger for an account.
- Generate trial balance.
- Basic P&L.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Accounts (
    AccountId INTEGER PRIMARY KEY,
    AccountCode TEXT,
    AccountName TEXT,
    AccountType TEXT, -- Asset, Liability, Income, Expense, Equity
    OpeningBalance REAL
);
CREATE TABLE JournalEntries (
    EntryId INTEGER PRIMARY KEY,
    EntryDate TEXT,
    Narration TEXT
);
CREATE TABLE JournalLines (
    LineId INTEGER PRIMARY KEY,
    EntryId INTEGER,
    AccountId INTEGER,
    Debit REAL,
    Credit REAL
);
```

## 5. WinForms UI Screens & Controls

- ChartOfAccountsForm
- JournalEntryForm (grid with debit/credit, balance check)
- LedgerViewForm
- TrialBalanceForm
- ProfitLossForm
- Dashboard

## 6. Acceptance Criteria

1. Accounts created by type.
2. Journal entry enforces debit = credit.
3. Ledger shows running balance.
4. Trial balance totals match.
5. P&L calculates income – expense.
6. Data consistent after multiple entries.

---
*End of PRD – Accounting Ledger & Bookkeeping App*