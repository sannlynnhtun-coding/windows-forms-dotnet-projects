using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetUsers;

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
                "SELECT user_id AS ID,name AS Name,user_name AS Username,type AS Type FROM user");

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
