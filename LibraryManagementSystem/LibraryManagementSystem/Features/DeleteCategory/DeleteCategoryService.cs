using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.DeleteCategory;

public sealed class DeleteCategoryService(IDatabaseConnections connections)
{
    public Result<DeleteCategoryResponse> Execute(DeleteCategoryRequest request)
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

            using (var books = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM tblbooks WHERE CategoryId=@id",
                ("@id", id)))
                if (Convert.ToInt32(books.ExecuteScalar()) > 0)
                    return Result<DeleteCategoryResponse>.ValidationError(
                        "Move or remove this category's books before deleting the category.");

            using (var command = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblcategory WHERE CategoryId=@id AND Category!='ALL'",
                ("@id", id)))
                if (command.ExecuteNonQuery() == 0)
                    return Result<DeleteCategoryResponse>.NotFoundError("Category not found.");

            transaction.Commit();

            return Result<DeleteCategoryResponse>.Success(new(id), "Data has been deleted.");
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
