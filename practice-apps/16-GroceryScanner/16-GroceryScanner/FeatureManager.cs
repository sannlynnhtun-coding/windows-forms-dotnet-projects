using GroceryScanner.Features.Business.GroceryScanner;
using GroceryScanner.Shared.Database;

namespace GroceryScanner;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<GroceryScannerDatabase>();

        #endregion

        #region GroceryScanner workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<GroceryScannerForm>();
        services.AddTransient<BarcodeCatalogForm>();
        services.AddTransient<GroceryScannerShowGroceryScannerService>();
        services.AddTransient<GroceryScannerTask>();
        services.AddTransient<GroceryScannerExecuteGroceryScannerService>();

        #endregion

        return services;
    }
}
