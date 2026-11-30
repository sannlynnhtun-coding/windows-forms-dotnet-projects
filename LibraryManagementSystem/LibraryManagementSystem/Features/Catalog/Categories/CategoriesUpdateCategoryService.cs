using Shared;
using System;
using System.Data;
using System.Linq;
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

            var command = connection.Sql(
                null,
                "UPDATE tblcategory SET Category=@name,DDecimal=@dewey WHERE CategoryId=@id",
                ("@name", request.Name),
                ("@dewey", request.DeweyDecimal),
                ("@id", id));
            int count = connection.Execute(command);

            if (count == 0)
                return Result<UpdateCategoryResponse>.NotFoundError("Category not found.");

            return Result<UpdateCategoryResponse>.Success(new(request.Name), "Category has been saved in the database.");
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
