using BakeryShop.Features.Business.BakeryShop;
using BakeryShop.Shared.Database;

namespace BakeryShop;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BakeryShopDatabase>();

        #endregion

        #region BakeryShop workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<BakeryShopForm>();
        services.AddTransient<ProductionEntryForm>();
        services.AddTransient<BakeryShopShowBakeryShopService>();
        services.AddTransient<BakeryShopTask>();
        services.AddTransient<BakeryShopExecuteBakeryShopService>();

        #endregion

        return services;
    }
}
