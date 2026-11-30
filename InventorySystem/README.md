# Inventory database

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
