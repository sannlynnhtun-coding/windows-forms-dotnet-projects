using PharmacyStock.Features.Business.PharmacyStock;
using PharmacyStock.Shared.Database;

namespace PharmacyStock;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PharmacyStockDatabase>();

        #endregion

        #region PharmacyStock workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<PharmacyStockForm>();
        services.AddTransient<MedicineBatchForm>();
        services.AddTransient<ReportsForm>();
        services.AddTransient<PharmacyStockShowPharmacyStockService>();
        services.AddTransient<PharmacyStockTask>();
        services.AddTransient<PharmacyStockExecutePharmacyStockService>();

        #endregion

        return services;
    }
}
