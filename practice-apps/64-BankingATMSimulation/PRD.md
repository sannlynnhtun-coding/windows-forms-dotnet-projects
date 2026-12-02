# Banking & ATM Simulation System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Educational or demo desktop simulation of basic banking and ATM operations.

**In Scope:**
- Account creation
- Deposit, withdrawal, transfer
- ATM interface simulation
- Mini statement
- Balance inquiry

**Out of Scope:**
- Real banking integration
- Security compliance full

## 2. Target Users

- Students (learning)
- Trainers
- Demo users

## 3. Core End-User Workflows & Features

- Create customer accounts.
- Perform deposit/withdrawal.
- Transfer between accounts.
- ATM login with PIN and transactions.
- View transaction history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Accounts (
    AccountId INTEGER PRIMARY KEY,
    AccountNo TEXT UNIQUE,
    CustomerName TEXT,
    Balance REAL,
    PIN TEXT,
    AccountType TEXT
);
CREATE TABLE Transactions (
    TransId INTEGER PRIMARY KEY,
    AccountId INTEGER,
    TransType TEXT, -- Deposit, Withdraw, Transfer
    Amount REAL,
    TransDate TEXT,
    Remarks TEXT,
    BalanceAfter REAL
);
```

## 5. WinForms UI Screens & Controls

- AccountCreateForm
- TellerForm (deposit/withdraw)
- TransferForm
- ATMForm (PIN entry, menu buttons, amount)
- MiniStatementForm
- Dashboard

## 6. Acceptance Criteria

1. Accounts created with unique number.
2. Deposit increases balance; withdrawal decreases (with sufficient funds check).
3. Transfer updates both accounts.
4. ATM PIN validated.
5. Transaction history accurate.
6. Balance always consistent.

---
*End of PRD – Banking & ATM Simulation System*