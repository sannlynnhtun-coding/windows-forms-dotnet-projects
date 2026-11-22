using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Categories;

public sealed class CategoriesCreateCategoryService(IDatabaseConnections connections)
{
    public Result<CreateCategoryResponse> CreateCategory(CreateCategoryRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty())
            return Result<CreateCategoryResponse>.ValidationError("Enter a category.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO tblcategory (Category,DDecimal) VALUES (@name,@dewey)",
                ("@name", request.Name),
                ("@dewey", request.DeweyDecimal));
            int count = command.ExecuteNonQuery();

            return Result<CreateCategoryResponse>.Success(new(request.Name), "Category has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
