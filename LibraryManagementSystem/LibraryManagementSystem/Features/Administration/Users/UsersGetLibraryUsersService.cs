using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Administration.Users;

public sealed class UsersGetLibraryUsersService(IDatabaseConnections connections)
{
    public Result<GetLibraryUsersResponse> GetLibraryUsers(GetLibraryUsersRequest request)
    {
        #region Get Library Users

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT UserId AS ID,Fullname AS Name,User_name AS UserName,UserRole AS Type FROM tbluser WHERE Status='Active'");

            return Result<GetLibraryUsersResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLibraryUsersResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLibraryUsersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
