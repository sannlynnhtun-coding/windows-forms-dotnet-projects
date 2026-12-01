using Shared;
using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

public sealed class ProductsCreateCategoryService(IDatabaseConnections connections)
{
    public Result<CreateCategoryResponse> CreateCategory(CreateCategoryRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Image == null)
            return Result<CreateCategoryResponse>.ValidationError(
                "Please fill out all category fields and select an image.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var id = connection.ExecuteScalar<int>(
                """
                INSERT INTO tblCategory (CategoryName, categoryImage)
                VALUES (@Name, @Image)
                RETURNING categoryId
                """,
                request);

            return Result<CreateCategoryResponse>.Success(new(id), "Category Saved");
        }
        catch (Exception ex)
        {
            return Result<CreateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
