using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.DeleteItem;

public sealed class DeleteItemService(IDatabaseConnections connections)
{
    public Result<DeleteItemResponse> Execute(DeleteItemRequest request)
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

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM tblitems WHERE ITEMID=@id",
                ("@id", request.Id));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<DeleteItemResponse>.NotFoundError("Record not found.");

            return Result<DeleteItemResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
