using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Items;

public sealed class ItemsDeleteEstateItemService(IDatabaseConnections connections)
{
    public Result<DeleteEstateItemResponse> DeleteEstateItem(DeleteEstateItemRequest request)
    {
        #region Validate input

        if (request.Id <= 0)
            return Result<DeleteEstateItemResponse>.InvalidDataError("Select an item.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (Convert.ToInt32(
                connection.ExecuteScalar(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM INVENTORY WHERE ITEMID=@id AND VOUCHERTYPE<>'OPENING STOCK'",
                ("@id", request.Id)))) > 0)
                return Result<DeleteEstateItemResponse>.ValidationError(
                    "Delete the referencing transactions first.");

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM INVENTORY WHERE ITEMID=@id",
                ("@id", request.Id)));

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM ItemMaster WHERE ITEMID=@id",
                ("@id", request.Id))) == 0)
                return Result<DeleteEstateItemResponse>.NotFoundError("Item not found.");

            transaction.Commit();

            return Result<DeleteEstateItemResponse>.Success(new(), "Item deleted.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteEstateItemResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteEstateItemResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
