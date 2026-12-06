using SpareParts.Features.Business.SpareParts;
using SpareParts.Shared.Database;

namespace SpareParts;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SparePartsDatabase>();

        #endregion

        #region SpareParts workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SpareParts.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SpareParts.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SparePartsForm>();

        services.AddTransient<PartCatalogForm>();

        services.AddTransient<SparePartsShowSparePartsService>();

        services.AddTransient<SparePartsTask>();

        services.AddTransient<SparePartsExecuteSparePartsService>();

        #endregion

        return services;
    }
}
