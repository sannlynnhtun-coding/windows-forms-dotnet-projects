using SupermarketBilling.Features.Business.SupermarketCheckout;
using SupermarketBilling.Shared.Database;

namespace SupermarketBilling;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SupermarketDatabase>();

        #endregion

        #region Supermarket checkout workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SupermarketBilling.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SupermarketBilling.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SupermarketCheckoutForm>();

        services.AddTransient<ProductListForm>();

        services.AddTransient<ReportsForm>();

        services.AddTransient<SupermarketCheckoutShowSupermarketCheckoutService>();

        services.AddTransient<SupermarketCheckoutSaleTask>();

        services.AddTransient<SupermarketCheckoutCompleteSupermarketSaleService>();

        #endregion

        return services;
    }
}
