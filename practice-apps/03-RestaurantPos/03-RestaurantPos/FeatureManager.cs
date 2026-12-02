using RestaurantPos.Features.Business.RestaurantPos;
using RestaurantPos.Shared.Database;

namespace RestaurantPos;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<RestaurantPosDatabase>();

        #endregion

        #region RestaurantPos workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<RestaurantPosForm>();
        services.AddTransient<MenuManagementForm>();
        services.AddTransient<KitchenDisplayForm>();
        services.AddTransient<RestaurantPosShowRestaurantPosService>();
        services.AddTransient<RestaurantPosTask>();
        services.AddTransient<RestaurantPosExecuteRestaurantPosService>();

        #endregion

        return services;
    }
}
