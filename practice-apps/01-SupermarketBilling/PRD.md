# Supermarket Billing & POS System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Provide a simple, reliable desktop Point of Sale and billing system that allows supermarket staff to quickly process sales, manage basic inventory, and generate invoices/receipts without internet dependency for core operations, while supporting optional Turso cloud sync for multi-device or backup scenarios.

**In Scope (MVP):**
- Product catalog management (add, edit, search, stock tracking)
- Fast billing/checkout with barcode support (keyboard wedge or manual entry)
- Customer optional capture
- Invoice generation and basic receipt printing
- Daily sales summary and stock reports
- User login with roles (Cashier, Manager)
- Local Turso SQLite database with schema ready for future Turso sync

**Out of Scope (MVP):**
- Multi-branch real-time sync
- Advanced promotions/discounts engine
- Online payment gateways
- Loyalty program
- Purchase order / supplier management
- GST/tax complex configurations (basic tax rate only)

## 2. Target Users

- **Cashiers:** Primary users for billing and checkout.
- **Store Managers / Owners:** Inventory updates, reports, user management.
- **Store Assistants:** Stock entry and product lookup.

Assumed computer literacy: Basic Windows usage. Interface must be keyboard-friendly and large-button oriented for speed.

## 3. Core End-User Workflows & Features

### 3.1 Login & Dashboard
- Secure login with username/password.
- Role-based access (Cashier sees only Billing; Manager sees all).
- Dashboard shows today’s sales total, low-stock alerts, quick links.

### 3.2 Product Management
- Add/Edit/Delete products: Name, SKU/Barcode, Category, Unit Price, Cost Price, Stock Qty, Tax Rate, Unit (pcs/kg).
- Search and filter products.
- Stock adjustment (in/out with reason).

### 3.3 Billing / POS Workflow (Core)
1. Open new bill.
2. Scan barcode or type product code/name → product added to bill grid with qty 1.
3. Adjust quantity, apply line discount if needed.
4. Optional: Select or add customer (name, phone).
5. View subtotal, tax, discount, grand total.
6. Choose payment method (Cash, Card, UPI – amount entry).
7. Complete sale → stock deducted, sale recorded, receipt preview/print.
8. Hold/Retrieve bill capability.

### 3.4 Reports
- Daily Sales Report (date range, total sales, items sold).
- Stock Report (current stock, low stock).
- Product-wise sales.

### 3.5 Settings
- Store name, address, logo path, default tax rate, receipt footer text.
- User management (Manager only).

## 4. Turso SQLite Database Tables

```sql
-- Users
CREATE TABLE Users (
    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT UNIQUE NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL CHECK(Role IN ('Cashier','Manager')),
    FullName TEXT,
    IsActive INTEGER DEFAULT 1
);

-- Categories
CREATE TABLE Categories (
    CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT UNIQUE NOT NULL
);

-- Products
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Barcode TEXT UNIQUE,
    CategoryId INTEGER,
    UnitPrice REAL NOT NULL,
    CostPrice REAL,
    StockQty REAL DEFAULT 0,
    TaxRate REAL DEFAULT 0,
    Unit TEXT DEFAULT 'pcs',
    IsActive INTEGER DEFAULT 1,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- Customers
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT,
    Phone TEXT UNIQUE,
    Address TEXT
);

-- Sales (Invoices)
CREATE TABLE Sales (
    SaleId INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleDate TEXT NOT NULL, -- ISO datetime
    CustomerId INTEGER,
    SubTotal REAL,
    TaxAmount REAL,
    DiscountAmount REAL,
    GrandTotal REAL,
    PaymentMethod TEXT,
    AmountPaid REAL,
    ChangeGiven REAL,
    UserId INTEGER,
    Status TEXT DEFAULT 'Completed',
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- SaleItems
CREATE TABLE SaleItems (
    SaleItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Qty REAL NOT NULL,
    UnitPrice REAL NOT NULL,
    Discount REAL DEFAULT 0,
    TaxRate REAL,
    LineTotal REAL,
    FOREIGN KEY (SaleId) REFERENCES Sales(SaleId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Settings
CREATE TABLE Settings (
    Key TEXT PRIMARY KEY,
    Value TEXT
);
```

Turso notes: Use `libsql` client for .NET. Schema is standard SQLite. Enable Turso sync later via database URL + auth token.

## 5. WinForms UI Screens & Controls

| Screen | Key Controls | Purpose |
|--------|--------------|---------|
| **LoginForm** | TextBox (Username, Password), Button (Login), Label (error) | Authentication |
| **MainDashboard** | MenuStrip / ToolStrip, StatusStrip, Labels (TodaySales, LowStockCount), Buttons (New Bill, Products, Reports) | Navigation hub |
| **ProductListForm** | DataGridView (products), TextBox (search), Buttons (Add, Edit, Delete, Stock Adjust), ComboBox (category filter) | Inventory management |
| **ProductEditForm** | TextBoxes (Name, Barcode, Prices, Stock, Tax), ComboBox (Category, Unit), NumericUpDown | Add/Edit product |
| **BillingForm** (Primary) | TextBox (barcode input – focused), DataGridView (bill items: Product, Qty, Price, Disc, Total), NumericUpDown (qty), Buttons (Add, Remove, Hold, Complete), Labels (SubTotal, Tax, GrandTotal), ComboBox (Payment Method), TextBox (Amount Paid) | Fast checkout |
| **CustomerSelectForm** | DataGridView or ListBox + search, Buttons (Select, New Customer) | Optional customer |
| **ReportsForm** | DateTimePicker (from/to), ComboBox (report type), DataGridView, Button (Generate, Export CSV, Print) | Reporting |
| **SettingsForm** | TextBoxes for store details, NumericUpDown (tax), Buttons (Save) | Configuration |
| **UserManagementForm** | DataGridView, Buttons (Add User, Reset Password) | Manager only |

**UX Guidelines:**
- BillingForm uses large fonts (14-16pt), Tab order optimized for keyboard.
- DataGridView bound to DataTable or BindingSource.
- Use System.Windows.Forms.PrintDocument or simple HTML-to-PDF for receipts.
- Keyboard shortcuts: F2 New Bill, F4 Complete, Esc Cancel.

## 6. Acceptance Criteria

1. **Login:** Valid credentials open Dashboard; invalid show error. Cashier cannot access Product/User screens.
2. **Product CRUD:** Manager can add product with barcode; product appears in list and is searchable by name/barcode.
3. **Billing Flow:** Scanning/entering barcode adds item to grid; changing qty updates totals correctly; completing sale reduces stock and creates Sale + SaleItems records.
4. **Stock Integrity:** Selling more than available stock is blocked or warns.
5. **Receipt:** After sale, user can preview/print a receipt showing store name, items, totals, payment.
6. **Reports:** Daily sales report shows correct totals matching completed sales for the date.
7. **Data Persistence:** All data survives application restart (Turso/SQLite file or remote).
8. **Performance:** Adding 20 items to a bill and completing sale takes < 3 seconds on average hardware.
9. **Error Handling:** Database errors show user-friendly messages; no unhandled exceptions.
10. **MVP Complete:** A cashier can process at least 10 sales in a session without manager intervention for basic products.

---
*End of PRD – Supermarket Billing & POS System*