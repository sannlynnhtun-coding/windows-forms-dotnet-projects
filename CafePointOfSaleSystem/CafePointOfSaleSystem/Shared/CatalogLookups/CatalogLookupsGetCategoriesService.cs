using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetCategoriesService(IDatabaseConnections connections)
{
    public Result<GetCategoriesResponse> GetCategories(GetCategoriesRequest request)
    {
        #region Get Categories

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var categories = new System.Collections.Generic.List<GetCategoriesItem>();
            using var rows = connection.ExecuteReader(
                "SELECT categoryId, CategoryName, categoryImage FROM tblCategory ORDER BY categoryId");

            while (rows.Read())
                categories.Add(
                    new(
                    rows.GetInt32(0),
                    rows.IsDBNull(1) ? null : rows.GetString(1),
                    rows.IsDBNull(2) ? null : (byte[])rows.GetValue(2)));

            return Result<GetCategoriesResponse>.Success(new(categories));
        }
        catch (Exception ex)
        {
            return Result<GetCategoriesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
