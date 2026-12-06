using JewelryBilling.Features.Business.JewelryBilling;
using JewelryBilling.Shared.Database;

namespace JewelryBilling;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<JewelryBillingDatabase>();

        #endregion

        #region JewelryBilling workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<JewelryBilling.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<JewelryBilling.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<JewelryBillingForm>();

        services.AddTransient<MetalRateForm>();

        services.AddTransient<JewelryBillingShowJewelryBillingService>();

        services.AddTransient<JewelryBillingTask>();

        services.AddTransient<JewelryBillingExecuteJewelryBillingService>();

        #endregion

        return services;
    }
}
