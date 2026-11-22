using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Administration.Users;

public sealed class UsersGetUserDetailsService(IDatabaseConnections connections)
{
    public Result<GetUserDetailsResponse> GetUserDetails(GetUserDetailsRequest request)
    {
        #region Get User Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT ACCOUNT_ID,ACCOUNT_NAME,ACCOUNT_USERNAME,ACCOUNT_TYPE FROM useraccounts WHERE ACCOUNT_ID=@id",
                ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetUserDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetUserDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetUserDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetUserDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
