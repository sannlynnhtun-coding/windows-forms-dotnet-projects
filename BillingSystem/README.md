# Billing database

Billing reads item prices through Dapper from its own Turso database. By default,
it creates an embedded database at `%LOCALAPPDATA%\BillingSystem\billing.db`.

For hosted Turso, set `BILLING_TURSO_URL` and `BILLING_TURSO_AUTH_TOKEN` in the
application environment. Use a database dedicated to Billing. The first bill
calculation creates the price table and fills missing prices with the original
defaults. Existing prices remain in place. Prices are stored in cents. Item
indexes 0–7 refer to the drinks and 8–15 to the cakes, in billing screen order.
