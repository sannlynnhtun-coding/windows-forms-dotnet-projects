using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.GetItems;

public sealed class GetItemsService(IDatabaseConnections connections)
{
    public Result<GetItemsResponse> Execute(GetItemsRequest request)
    {
        #region Get Items

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT * FROM tblitems WHERE ITEMID LIKE @search OR NAME LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetItemsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetItemsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetItemsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
