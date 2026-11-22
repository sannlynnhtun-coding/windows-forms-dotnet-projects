using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.GetUsers;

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
                "SELECT USERID,U_NAME AS [Name],U_UNAME AS Username,U_TYPE AS Role FROM tblUser WHERE (U_NAME+' '+U_UNAME+' '+U_TYPE) LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetUsersResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
