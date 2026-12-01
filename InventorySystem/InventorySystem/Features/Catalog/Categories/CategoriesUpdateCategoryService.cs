using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Categories;

public sealed class CategoriesUpdateCategoryService(IDatabaseConnections connections)
{
    public Result<UpdateCategoryResponse> UpdateCategory(UpdateCategoryRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Name.IsNullOrEmpty())
            return Result<UpdateCategoryResponse>.ValidationError("Complete all required fields.");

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
                    return Result<UpdateCategoryResponse>.NotFoundError("Category not found.");

                oldName = Convert.ToString(value);
            }

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblsettings SET DESCRIPTION=@name WHERE ID=@id",
                ("@name", request.Name),
                ("@id", request.Id)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblautonumber SET DESCRIPTION=@name WHERE DESCRIPTION=@old",
                ("@name", request.Name),
                ("@old", oldName)));

            connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblitems SET TYPE=@name WHERE TYPE=@old",
                ("@name", request.Name),
                ("@old", oldName)));

            transaction.Commit();

            return Result<UpdateCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateCategoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
