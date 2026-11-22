using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Items;

public sealed class ItemsGetItemDetailsService(IDatabaseConnections connections)
{
    public Result<GetItemDetailsResponse> GetItemDetails(GetItemDetailsRequest request)
    {
        #region Get Item Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM tblitems WHERE ITEMID=@id", ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetItemDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetItemDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetItemDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetItemDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
