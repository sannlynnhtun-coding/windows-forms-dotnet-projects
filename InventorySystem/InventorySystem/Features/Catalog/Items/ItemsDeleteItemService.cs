using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Items;

public sealed class ItemsDeleteItemService(IDatabaseConnections connections)
{
    public Result<DeleteItemResponse> DeleteItem(DeleteItemRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<DeleteItemResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM tblitems WHERE ITEMID=@id",
                ("@id", request.Id));
            int changed = connection.Execute(command);

            if (changed == 0)
                return Result<DeleteItemResponse>.NotFoundError("Record not found.");

            return Result<DeleteItemResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteItemResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteItemResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
