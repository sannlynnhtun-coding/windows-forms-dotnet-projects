# Cafe Point of Sale database

## Application overview

Sign in, choose items for the café cart, then take payment and record the sale. Open [CafePointOfSaleSystem.slnx](CafePointOfSaleSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Checkout workflow](CafePointOfSaleSystem/Features/Home/Checkout) to find [Form1](CafePointOfSaleSystem/Features/Home/Checkout/Form1.cs). [Login → SignIn](CafePointOfSaleSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

Username and password come from the selected or imported database. Use an account assigned in that database.

Cafe Point of Sale uses a dedicated Turso database through Dapper. To migrate
an existing SQL Server installation, use Python 3, `sqlcmd`, and an account
with read access to the source. To migrate the supplied MDF and LDF, attach
copies to SQL Server or LocalDB first.

Run the importer from the repository root while writes to the source are paused:

```powershell
python CafePointOfSaleSystem/import_sql_server.py localhost Database1 "$env:LOCALAPPDATA\CafePointOfSaleSystem\cafe.db"
```

The importer creates a new SQLite file and preserves catalog images, user
records, sales, and identity sequences. Product prices are stored as integer
cents to preserve the original two-decimal precision.

For hosted Turso, import the file into a database dedicated to Cafe Point of
Sale. Set `CAFE_POS_TURSO_URL` and `CAFE_POS_TURSO_AUTH_TOKEN` in the
application environment.
