using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Administration.Users;

public sealed class UsersGetUsersService(IDatabaseConnections connections)
{
    public Result<GetUsersResponse> GetUsers(GetUsersRequest request)
    {
        #region Get Users

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT user_id AS Id,name AS Name,username AS Username,type AS Type FROM tbluser WHERE CAST(user_id AS TEXT) LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetUsersResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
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
