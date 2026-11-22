using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetCategoriesService(Func<Database1Entities> createContext)
{
    public Result<GetCategoriesResponse> GetCategories(GetCategoriesRequest request)
    {
        #region Get Categories

        try
        {
            using var context = createContext();
            var categories = context
                .tblCategory
                .AsNoTracking()
                .OrderBy(category => category.categoryId)
                .ToList()
                .Select(
                    category => new GetCategoriesItem(
                    category.categoryId,
                    category.CategoryName,
                    category.categoryImage))
                .ToList();

            return Result<GetCategoriesResponse>.Success(new(categories));
        }
        catch (Exception ex)
        {
            return Result<GetCategoriesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
