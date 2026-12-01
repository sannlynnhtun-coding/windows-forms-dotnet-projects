using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public sealed class CatalogMaintenanceGetPracticeProductsService(PracticeDatabase database, CatalogCapability catalog)
{
    public Result<GetPracticeProductsResponse> GetPracticeProducts(
        GetPracticeProductsRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the GetPracticeProducts action

        return database.Read(
            connection =>
        {
            if (connection.Number(null, "SELECT COUNT(*) FROM Scope WHERE ScopeId=@s", ("@s", request.ScopeId)) != 1)
                return Result<GetPracticeProductsResponse>.NotFoundError(
                    "Practice title scope not found. Create sample data first.");

            var products = catalog
                .Products(
                connection,
                null,
                request.ScopeId,
                request.Search,
                request.Category,
                request.ActiveOnly)
                .Select(
                    product => new CatalogProductView(
                    product.ProductId,
                    product.Sku,
                    product.Name,
                    product.Unit,
                    product.UnitPriceScaled / 10000m,
                    product.Category,
                    product.Active,
                    product.Revision,
                    product.QuantityScaled / 1000m))
                .ToArray();

            return Result<GetPracticeProductsResponse>.Success(new(products));
        },
            cancellationToken);

        #endregion
    }
}
