# Inventory database

## Application overview

Manage item catalogs, suppliers, stock receipts, and stock issues from Home. Open [InventorySystem.slnx](InventorySystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](InventorySystem/Features/Home/Dashboard) to find [Form1](InventorySystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](InventorySystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled SQL sample account uses username `admin` and password `admin` after the sample is imported. For any other database, use the credentials assigned there.

Inventory uses a dedicated Turso database through Dapper. To migrate an existing
MySQL installation, export a UTF-8 phpMyAdmin SQL dump with complete INSERT
statements. Run the importer from the repository root:

```powershell
python InventorySystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\InventorySystem\inventory.db"
```

The importer creates a new SQLite file and preserves rows, user hashes, and
auto-increment positions. It refuses an existing output path. The bundled
`db_inventory.sql` can be used for testing.

For hosted Turso, import the converted SQLite file into a database dedicated to
Inventory. Set `INVENTORY_TURSO_URL` and `INVENTORY_TURSO_AUTH_TOKEN` in the
application's environment.
