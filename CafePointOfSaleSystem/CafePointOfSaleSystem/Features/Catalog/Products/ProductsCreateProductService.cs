using Shared;
using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

public sealed class ProductsCreateProductService(IDatabaseConnections connections)
{
    public Result<CreateProductResponse> CreateProduct(CreateProductRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || !decimal.TryParse(request.Price, out var price) || price < 0
            || !request.CategoryId.HasValue
            || request.Image == null)
            return Result<CreateProductResponse>.ValidationError(
                "Please fill out all product fields with a valid price and image.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (connection.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM tblCategory WHERE categoryId = @CategoryId",
                new
                {
                    request.CategoryId
                },
                transaction) == 0)
                return Result<CreateProductResponse>.NotFoundError("Category not found.");

            var roundedPrice = decimal.Round(price, 2, MidpointRounding.AwayFromZero);

            if (roundedPrice > 9999999999999999.99m)
                return Result<CreateProductResponse>.ValidationError("The price exceeds the supported range.");

            var id = connection.ExecuteScalar<int>(
                """
                INSERT INTO tblProduct (productName, productPriceCents, categoryId, productImage)
                VALUES (@Name, @PriceCents, @CategoryId, @Image)
                RETURNING productId
                """,
                new
                {
                    request.Name,
                    PriceCents = decimal.ToInt64(roundedPrice * 100m),
                    request.CategoryId,
                    request.Image
                },
                transaction);

            transaction.Commit();

            return Result<CreateProductResponse>.Success(new(id), "Product Saved");
        }
        catch (Exception ex)
        {
            return Result<CreateProductResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
