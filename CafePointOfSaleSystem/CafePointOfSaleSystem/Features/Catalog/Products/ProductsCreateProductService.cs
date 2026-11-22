using Shared;
using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

public sealed class ProductsCreateProductService(Func<Database1Entities> createContext)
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
            using var context = createContext();

            if (!context.tblCategory.Any(category => category.categoryId == request.CategoryId.Value))
                return Result<CreateProductResponse>.NotFoundError("Category not found.");

            var product = new tblProduct
            {
                productName = request.Name,
                productPrice = price,
                categoryId = request.CategoryId,
                productImage = request.Image
            };

            context.tblProduct.Add(product);

            context.SaveChanges();

            return Result<CreateProductResponse>.Success(new(product.productId), "Product Saved");
        }
        catch (Exception ex)
        {
            return Result<CreateProductResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
