using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.UpdateItem;

public sealed class UpdateItemService(IDatabaseConnections connections)
{
    public Result<UpdateItemResponse> Execute(UpdateItemRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Name.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Category.IsNullOrEmpty()
            || request.Unit.IsNullOrEmpty())
            return Result<UpdateItemResponse>.ValidationError("Complete all required fields.");

        if (!decimal.TryParse(request.Price, out var price) || price < 0)
            return Result<UpdateItemResponse>.ValidationError("Enter a valid nonnegative price.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE tblitems SET NAME=@name,DESCRIPTION=@description,TYPE=@category,PRICE=@price,UNIT=@unit WHERE ITEMID=@id",
                ("@name", request.Name),
                ("@description", request.Description),
                ("@category", request.Category),
                ("@price", price),
                ("@unit", request.Unit),
                ("@id", request.Id));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<UpdateItemResponse>.NotFoundError("Record not found.");

            return Result<UpdateItemResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateItemResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateItemResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
