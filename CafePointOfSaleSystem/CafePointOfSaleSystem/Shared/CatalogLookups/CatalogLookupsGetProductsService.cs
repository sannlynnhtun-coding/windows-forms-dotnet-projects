using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetProductsService(Func<Database1Entities> createContext)
{
    public Result<GetProductsResponse> GetProducts(GetProductsRequest request)
    {
        #region Get Products

        try
        {
            using var context = createContext();
            IQueryable<tblProduct> query = context.tblProduct.AsNoTracking();

            if (request.CategoryId.HasValue)
                query = query.Where(product => product.categoryId == request.CategoryId.Value);

            var products = query
                .OrderBy(product => product.productId)
                .ToList()
                .Select(
                    product => new GetProductsItem(
                    product.productId,
                    product.productName,
                    product.productPrice,
                    product.categoryId,
                    product.productImage))
                .ToList();

            return Result<GetProductsResponse>.Success(new(products));
        }
        catch (Exception ex)
        {
            return Result<GetProductsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
