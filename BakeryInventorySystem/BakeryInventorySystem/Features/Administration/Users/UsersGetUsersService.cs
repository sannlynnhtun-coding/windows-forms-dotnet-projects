using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Administration.Users;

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
                "SELECT USERID,U_NAME AS [Name],U_UNAME AS Username,U_TYPE AS Role FROM tblUser WHERE (U_NAME||' '||U_UNAME||' '||U_TYPE) LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetUsersResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
