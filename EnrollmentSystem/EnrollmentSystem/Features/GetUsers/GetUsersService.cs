using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetUsers;

public sealed class GetUsersService(IDatabaseConnections connections)
{
    public Result<GetUsersResponse> Execute(GetUsersRequest request)
    {
        #region Get Users

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT ACCOUNT_ID,ACCOUNT_NAME AS 'Full Name',ACCOUNT_USERNAME AS Username,ACCOUNT_TYPE AS Type FROM useraccounts");

            return Result<GetUsersResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetUsersResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUsersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
