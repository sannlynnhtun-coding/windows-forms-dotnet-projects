using System;
using MemberManagementSystem.Shared;

namespace MemberManagementSystem.Shared.DatabaseSetup;

public sealed class DatabaseSetupInitializeMemberDatabaseService(MemberDatabase database)
{
    public Result<InitializeMemberDatabaseResponse> InitializeMemberDatabase(InitializeMemberDatabaseRequest request)
    {
        #region Initialize Member Database

        try
        {
            using var connection = database.OpenConnection();
            const string sql = "CREATE TABLE IF NOT EXISTS member (ID INTEGER PRIMARY KEY AUTOINCREMENT, firstname TEXT, lastname TEXT, address TEXT, age TEXT, gender TEXT)";

            connection.Execute(sql);

            return Result<InitializeMemberDatabaseResponse>.Success(new());
        }
        catch (Exception ex)
        {
            return Result<InitializeMemberDatabaseResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
