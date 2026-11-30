using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Items;

public sealed class ItemsUpdateItemService(IDatabaseConnections connections)
{
    public Result<UpdateItemResponse> UpdateItem(UpdateItemRequest request)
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

            var command = connection.Sql(
                null,
                "UPDATE tblitems SET NAME=@name,DESCRIPTION=@description,TYPE=@category,PRICE=@price,UNIT=@unit WHERE ITEMID=@id",
                ("@name", request.Name),
                ("@description", request.Description),
                ("@category", request.Category),
                ("@price", price),
                ("@unit", request.Unit),
                ("@id", request.Id));
            int changed = connection.Execute(command);

            if (changed == 0)
                return Result<UpdateItemResponse>.NotFoundError("Record not found.");

            return Result<UpdateItemResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
