# Member Management database

## Application overview

Open the member list, search members, and use the maintenance actions to add or edit records. Open [MemberManagementSystem.slnx](MemberManagementSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Members workflow](MemberManagementSystem/Features/Home/Members) to find [Main](MemberManagementSystem/Features/Home/Members/Main.cs).

## Sign-in

Username and password are not required. The application opens Home directly.

Member Management uses Dapper with the Turso ADO.NET provider. It opens the existing
`Database/db_mem.db` file beside the application by default and creates the member
table on first launch if needed.

To use a hosted Turso database, set `MEMBER_MANAGEMENT_TURSO_URL` and
`MEMBER_MANAGEMENT_TURSO_AUTH_TOKEN` in the application's environment. Use a dedicated
database for this application and supply the token through your secret store or
deployment environment. The hosted connection uses the data already present in
that database. To retain local records when switching to a hosted database, import
the existing SQLite file into the dedicated Turso database before switching.
