using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Categories;

public sealed class CategoriesDeleteCategoryService(IDatabaseConnections connections)
{
    public Result<DeleteCategoryResponse> DeleteCategory(DeleteCategoryRequest request)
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

            {
                var get = connection.Sql(
                transaction,
                "SELECT DESCRIPTION FROM tblsettings WHERE ID=@id AND PARA='Category'",
                ("@id", request.Id));
                var value = connection.ExecuteScalar(get);

                if (value is null)
                    return Result<DeleteCategoryResponse>.NotFoundError("Category not found.");

                oldName = Convert.ToString(value);
            }

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblitems WHERE TYPE=@name",
                ("@name", oldName))) > 0)
                return Result<DeleteCategoryResponse>.ValidationError("Category is used by existing items.");

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblsettings WHERE ID=@id",
                ("@id", request.Id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblautonumber WHERE DESCRIPTION=@name",
                ("@name", oldName)));

            transaction.Commit();

            return Result<DeleteCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
