using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Items;

public sealed class ItemsGetItemsService(IDatabaseConnections connections)
{
    public Result<GetItemsResponse> GetItems(GetItemsRequest request)
    {
        #region Get Items

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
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
