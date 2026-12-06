using GarmentPos.Features.Business.GarmentPos;
using GarmentPos.Shared.Database;

namespace GarmentPos;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<GarmentPosDatabase>();

        #endregion

        #region GarmentPos workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<GarmentPos.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<GarmentPos.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<GarmentPosForm>();

        services.AddTransient<VariantStockForm>();

        services.AddTransient<GarmentPosShowGarmentPosService>();

        services.AddTransient<GarmentPosTask>();

        services.AddTransient<GarmentPosExecuteGarmentPosService>();

        #endregion

        return services;
    }
}
