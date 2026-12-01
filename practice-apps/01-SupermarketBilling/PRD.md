# Supermarket Billing & POS System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Provide a simple, reliable desktop Point of Sale and billing system that allows supermarket staff to quickly process sales, manage basic inventory, and generate invoices/receipts without internet dependency for core operations, while supporting optional Turso cloud sync.
- **In Scope (MVP)**:
  - Product catalog management (add, edit, search, stock tracking)
  - Fast billing/checkout with barcode support (keyboard wedge or manual entry)
  - Customer optional capture
  - Invoice generation and basic receipt preview
  - Daily sales summary and stock reports
  - User login with roles (`Cashier`, `Manager`)
  - Local Turso SQLite database with schema ready for future Turso sync

## 2. Target Users
- **Cashiers**: Primary users for billing and checkout.
- **Store Managers / Owners**: Inventory updates, reports, user management.
- **Store Assistants**: Stock entry and product lookup.

## 3. Core End-User Workflows & Features
1. **Login & Dashboard**: Role-based access (`Cashier` / `Manager`), today's sales total, low-stock alerts.
2. **Product Management**: Add/Edit products (Name, Barcode, Category, UnitPrice, CostPrice, StockQty, TaxRate, Unit), search/filter.
3. **Billing / POS Workflow**: Scan barcode or select product, adjust quantity, view subtotal/tax/grand total, choose payment method (`Cash`, `Card`, `UPI`), complete sale (deducts stock, records `Sales` + `SaleItems`, shows receipt).
4. **Reports**: Daily Sales Report and Low Stock Report.
5. **Settings**: Store name, default tax rate.

## 4. Turso SQLite Database Tables
`Users`, `Categories`, `Products`, `Customers`, `Sales`, `SaleItems`, `Settings`.

## 5. WinForms UI Screens & Controls
- `SupermarketCheckoutForm` with Role Login, Fast Billing/POS tab (Barcode input, Cart grid, Payment & Receipt), Products/Inventory tab, and Reports tab.

## 6. Acceptance Criteria
- Login validates roles; Cashier/Manager access works.
- Product CRUD & barcode lookup work.
- Completing a sale deducts stock atomically and records `Sales` + `SaleItems`.
- Selling more than available stock is blocked.
- Daily sales report matches completed sales.
- `dotnet build` passes with 0 warnings and 0 errors.
