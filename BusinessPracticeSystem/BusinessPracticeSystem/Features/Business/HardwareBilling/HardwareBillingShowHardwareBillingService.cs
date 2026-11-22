using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public sealed class HardwareBillingShowHardwareBillingService(
    PracticeDatabase database,
    CatalogCapability catalog,
    SalePosting posting)
{
    public Result<ShowHardwareBillingResponse> ShowHardwareBilling(
        ShowHardwareBillingRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowHardwareBilling action

        if (request.ScopeId != database.Context.Scope(10))
            return Result<ShowHardwareBillingResponse>.InvalidDataError("Choose the hardware practice scope.");

        return database.Read(
            connection => Result<ShowHardwareBillingResponse>.Success(
            new(
            catalog
                .Products(connection, null, request.ScopeId, activeOnly: true)
                .Select(
                product => new HardwareProduct(
                product.ProductId,
                product.Sku,
                product.Name,
                product.Unit,
                product.UnitPriceScaled / 10000m,
                product.Revision,
                product.QuantityScaled / 1000m))
                .ToArray(),
            posting.Recent(connection, request.ScopeId))),
            cancellationToken);

        #endregion
    }
}
