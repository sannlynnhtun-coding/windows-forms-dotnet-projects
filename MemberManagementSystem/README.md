# Member Management database

Member Management uses Dapper with the Turso ADO.NET provider. It opens the existing
`Database/db_mem.db` file beside the application by default and creates the member
table on first launch if needed.

To use a hosted Turso database, set `MEMBER_MANAGEMENT_TURSO_URL` and
`MEMBER_MANAGEMENT_TURSO_AUTH_TOKEN` in the application's environment. Use a dedicated
database for this application and supply the token through your secret store or
deployment environment. The hosted connection uses the data already present in
that database. To retain local records when switching to a hosted database, import
the existing SQLite file into the dedicated Turso database before switching.
