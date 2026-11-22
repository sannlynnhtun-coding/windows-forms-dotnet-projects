using CafePointOfSaleSystem.Features.ShowCafeSaleScreen;
using CafePointOfSaleSystem.Features.RemoveCartItem;
using CafePointOfSaleSystem.Features.AddCartItem;
using CafePointOfSaleSystem.Features.TakeCafePayment;
using CafePointOfSaleSystem.Features.RecordCafeSale;
using CafePointOfSaleSystem.Features.CreateCategory;
using CafePointOfSaleSystem.Features.CreateProduct;
using CafePointOfSaleSystem.Features.GetProducts;
using CafePointOfSaleSystem.Features.GetCategories;
using CafePointOfSaleSystem.Features.RegisterUser;
using CafePointOfSaleSystem.Features.AuthenticateUser;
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
