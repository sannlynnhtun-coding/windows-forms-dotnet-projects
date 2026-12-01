# Human Resources database

Human Resources uses its own Turso database through Dapper. To migrate an
existing SQL Server installation, use Python 3, `sqlcmd`, and an account with
read access to the source database. If you are starting with the supplied MDF
and LDF, attach copies of them to a compatible SQL Server or LocalDB instance.

Run the importer from the repository root while writes to the source are paused:

```powershell
python HumanResourceManagementSystem/import_sql_server.py localhost HRMS_DB "$env:LOCALAPPDATA\HumanResourceManagementSystem\hrms.db"
```

The importer refuses an existing destination. It copies the HRMS tables and
removes SQL Server's fixed-width padding from identifiers and other CHAR fields.

For hosted Turso, import the converted SQLite file into a database dedicated to
Human Resources. Set `HRMS_TURSO_URL` and `HRMS_TURSO_AUTH_TOKEN` in the app's
environment. The in-app backup action creates a SQLite snapshot for local
databases. Use Turso's hosted backup controls for a hosted database.
