using Shared;
using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

public sealed class ProductsCreateCategoryService(Func<Database1Entities> createContext)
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
            using var context = createContext();
            var category = new tblCategory
            {
                CategoryName = request.Name,
                categoryImage = request.Image
            };

            context.tblCategory.Add(category);

            context.SaveChanges();

            return Result<CreateCategoryResponse>.Success(new(category.categoryId), "Category Saved");
        }
        catch (Exception ex)
        {
            return Result<CreateCategoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
