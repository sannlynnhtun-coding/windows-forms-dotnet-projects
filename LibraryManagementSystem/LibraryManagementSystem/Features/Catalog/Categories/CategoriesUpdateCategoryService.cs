using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Categories;

public sealed class CategoriesUpdateCategoryService(IDatabaseConnections connections)
{
    public Result<UpdateCategoryResponse> UpdateCategory(UpdateCategoryRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<UpdateCategoryResponse>.ValidationError("Enter a category.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdateCategoryResponse>.InvalidDataError("Select a category.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE tblcategory SET Category=@name,DDecimal=@dewey WHERE CategoryId=@id",
                ("@name", request.Name),
                ("@dewey", request.DeweyDecimal),
                ("@id", id));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateCategoryResponse>.NotFoundError("Category not found.");

            return Result<UpdateCategoryResponse>.Success(new(request.Name), "Category has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
