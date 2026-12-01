using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetProductsService(IDatabaseConnections connections)
{
    public Result<GetProductsResponse> GetProducts(GetProductsRequest request)
    {
        #region Get Products

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var products = new System.Collections.Generic.List<GetProductsItem>();
            using var rows = connection.ExecuteReader(
                """
                SELECT productId, productName, productPriceCents, categoryId, productImage
                FROM tblProduct
                WHERE @CategoryId IS NULL OR categoryId = @CategoryId
                ORDER BY productId
                """,
                request);

            while (rows.Read())
                products.Add(
                    new(
                    rows.GetInt32(0),
                    rows.IsDBNull(1) ? null : rows.GetString(1),
                    rows.IsDBNull(2) ? null : rows.GetInt64(2) / 100m,
                    rows.IsDBNull(3) ? null : rows.GetInt32(3),
                    rows.IsDBNull(4) ? null : (byte[])rows.GetValue(4)));

            return Result<GetProductsResponse>.Success(new(products));
        }
        catch (Exception ex)
        {
            return Result<GetProductsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
