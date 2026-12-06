using ElectronicsStock.Features.Business.ElectronicsStock;
using ElectronicsStock.Shared.Database;

namespace ElectronicsStock;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ElectronicsStockDatabase>();

        #endregion

        #region ElectronicsStock workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ElectronicsStock.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ElectronicsStock.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ElectronicsStockForm>();

        services.AddTransient<SerialEntryForm>();

        services.AddTransient<ElectronicsStockShowElectronicsStockService>();

        services.AddTransient<ElectronicsStockTask>();

        services.AddTransient<ElectronicsStockExecuteElectronicsStockService>();

        #endregion

        return services;
    }
}
