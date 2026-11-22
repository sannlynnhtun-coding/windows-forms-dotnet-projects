using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.DeleteEstateItem;

public sealed class DeleteEstateItemService(IDatabaseConnections connections)
{
    public Result<DeleteEstateItemResponse> Execute(DeleteEstateItemRequest request)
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

            using (var references = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM INVENTORY WHERE ITEMID=@id AND VOUCHERTYPE<>'OPENING STOCK'",
                ("@id", request.Id)))
                if (Convert.ToInt32(references.ExecuteScalar()) > 0)
                    return Result<DeleteEstateItemResponse>.ValidationError(
                        "Delete the referencing transactions first.");

            using (var inventory = Sql.Command(
                connection,
                transaction,
                "DELETE FROM INVENTORY WHERE ITEMID=@id",
                ("@id", request.Id)))
                inventory.ExecuteNonQuery();

            using (var item = Sql.Command(
                connection,
                transaction,
                "DELETE FROM ItemMaster WHERE ITEMID=@id",
                ("@id", request.Id)))
                if (item.ExecuteNonQuery() == 0)
                    return Result<DeleteEstateItemResponse>.NotFoundError("Item not found.");

            transaction.Commit();

            return Result<DeleteEstateItemResponse>.Success(new(), "Item deleted.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
