# Billing database

## Application overview

Build a bill from its item catalog, set quantities, and review the total on the main screen. Open [BillingSystem.slnx](BillingSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Billing workflow](BillingSystem/Features/Home/Billing) to find [Form1](BillingSystem/Features/Home/Billing/Form1.cs).

## Sign-in

Username and password are not required. The application opens Home directly.

Billing reads item prices through Dapper from its own Turso database. By default,
it creates an embedded database at `%LOCALAPPDATA%\BillingSystem\billing.db`.

For hosted Turso, set `BILLING_TURSO_URL` and `BILLING_TURSO_AUTH_TOKEN` in the
application environment. Use a database dedicated to Billing. The first bill
calculation creates the price table and fills missing prices with the original
defaults. Existing prices remain in place. Prices are stored in cents. Item
indexes 0–7 refer to the drinks and 8–15 to the cakes, in billing screen order.
