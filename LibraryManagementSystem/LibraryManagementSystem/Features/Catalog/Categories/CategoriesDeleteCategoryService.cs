using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Categories;

public sealed class CategoriesDeleteCategoryService(IDatabaseConnections connections)
{
    public Result<DeleteCategoryResponse> DeleteCategory(DeleteCategoryRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeleteCategoryResponse>.InvalidDataError("Select a category.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblbooks WHERE CategoryId=@id",
                ("@id", id))) > 0)
                return Result<DeleteCategoryResponse>.ValidationError(
                    "Move or remove this category's books before deleting the category.");

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblcategory WHERE CategoryId=@id AND Category!='ALL'",
                ("@id", id))) == 0)
                return Result<DeleteCategoryResponse>.NotFoundError("Category not found.");

            transaction.Commit();

            return Result<DeleteCategoryResponse>.Success(new(id), "Data has been deleted.");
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
