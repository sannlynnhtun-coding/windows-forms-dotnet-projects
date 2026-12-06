using StationeryStock.Features.Business.StationeryStock;
using StationeryStock.Shared.Database;

namespace StationeryStock;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<StationeryStockDatabase>();

        #endregion

        #region StationeryStock workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<StationeryStock.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<StationeryStock.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<StationeryStockForm>();

        services.AddTransient<StockAlertForm>();

        services.AddTransient<StationeryStockShowStationeryStockService>();

        services.AddTransient<StationeryStockTask>();

        services.AddTransient<StationeryStockExecuteStationeryStockService>();

        #endregion

        return services;
    }
}
