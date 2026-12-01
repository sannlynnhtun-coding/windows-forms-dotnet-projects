using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Catalog.Categories;

public sealed class CategoriesCreateCategoryService(IDatabaseConnections connections)
{
    public Result<CreateCategoryResponse> CreateCategory(CreateCategoryRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreateCategoryResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblsettings(DESCRIPTION,PARA) VALUES(@name,'Category')",
                ("@name", request.Name)));

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblautonumber(STRT,`END`,`INCREMENT`,DESCRIPTION) VALUES(@prefix,1,1,@name)",
                ("@prefix", request.Name.Substring(0, 1) + "0000"),
                ("@name", request.Name)));

            transaction.Commit();

            return Result<CreateCategoryResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateCategoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
