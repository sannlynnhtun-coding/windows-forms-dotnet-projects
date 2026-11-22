using CafePointOfSaleSystem.Features.Sales.Checkout;
using CafePointOfSaleSystem.Features.Catalog.Products;
using CafePointOfSaleSystem.Shared.CatalogLookups;
using CafePointOfSaleSystem.Features.Security.Registration;
using CafePointOfSaleSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace CafePointOfSaleSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<System.Func<Database1Entities>>(_ => () => new Database1Entities());

        services.AddRegisterUserFeature();

        services.AddGetCategoriesFeature();

        services.AddProductsScreen();

        services.AddGetProductsFeature();

        services.AddCreateProductFeature();

        services.AddCreateCategoryFeature();

        services.AddRecordCafeSaleFeature();

        services.AddTakeCafePaymentFeature();

        services.AddAddCartItemFeature();

        services.AddRemoveCartItemFeature();

        services.AddAuthenticateUserFeature();

        services.AddShowCafeSaleScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
