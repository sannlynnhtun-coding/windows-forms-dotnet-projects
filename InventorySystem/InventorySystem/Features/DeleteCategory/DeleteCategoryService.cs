using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.DeleteCategory;

public sealed class DeleteCategoryService(IDatabaseConnections connections)
{
    public Result<DeleteCategoryResponse> Execute(DeleteCategoryRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<DeleteCategoryResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string oldName;

            using (var get = Sql.Command(
                connection,
                transaction,
                "SELECT DESCRIPTION FROM tblsettings WHERE ID=@id AND PARA='Category' FOR UPDATE",
                ("@id", request.Id)))
            {
                var value = get.ExecuteScalar();

                if (value is null)
                    return Result<DeleteCategoryResponse>.NotFoundError("Category not found.");

                oldName = Convert.ToString(value);
            }

            using (var check = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblitems WHERE TYPE=@name",
                ("@name", oldName)))
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return Result<DeleteCategoryResponse>.ValidationError("Category is used by existing items.");

            using (var remove = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblsettings WHERE ID=@id",
                ("@id", request.Id)))
                remove.ExecuteNonQuery();

            using (var seq = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblautonumber WHERE DESCRIPTION=@name",
                ("@name", oldName)))
                seq.ExecuteNonQuery();

            transaction.Commit();

            return Result<DeleteCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteCategoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
