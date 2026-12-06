# Bakery Inventory database

## Application overview

Track bakery items, purchases, and stock issues. Use Home to open stock and inventory reports. Open [BakeryInventorySystem.slnx](BakeryInventorySystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](BakeryInventorySystem/Features/Home/Dashboard) to find [Form1](BakeryInventorySystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](BakeryInventorySystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

Username and password come from the selected or imported database. Use an account assigned in that database.

Bakery Inventory uses its own Turso database through Dapper. To convert an
existing Access database, use Python 3, JDK 17 or later, and a directory with
the following JARs from Maven Central:

| Group | Artifact | Version |
| --- | --- | --- |
| com.healthmarketscience.jackcess | jackcess | 4.0.8 |
| com.healthmarketscience.jackcess | jackcess-encrypt | 4.0.3 |
| org.apache.commons | commons-lang3 | 3.14.0 |
| commons-logging | commons-logging | 1.2 |
| org.bouncycastle | bcprov-jdk18on | 1.78.1 |

Set `BAKERY_ACCESS_PASSWORD` in the importer process environment if the source
file is encrypted. Run this from the repository root:

```powershell
python BakeryInventorySystem/import_access.py path/to/dbBakeshop.accdb "$env:LOCALAPPDATA\BakeryInventorySystem\bakery.db" path/to/jars
```

The importer opens the Access file read-only and refuses to overwrite the
output. It copies products, receipts, issues, users, and numbering counters.
The bundled Access file can be used as a migration fixture.

For hosted Turso, import the converted SQLite file into a database dedicated to
Bakery Inventory. Set `BAKERY_INVENTORY_TURSO_URL` and
`BAKERY_INVENTORY_TURSO_AUTH_TOKEN` in the application environment.
