using WarehouseControl.Features.Business.WarehouseControl;
using WarehouseControl.Shared.Database;

namespace WarehouseControl;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<WarehouseControlDatabase>();

        #endregion

        #region WarehouseControl workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<WarehouseControl.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<WarehouseControl.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<WarehouseControlForm>();

        services.AddTransient<GoodsReceiptForm>();

        services.AddTransient<WarehouseControlShowWarehouseControlService>();

        services.AddTransient<WarehouseControlTask>();

        services.AddTransient<WarehouseControlExecuteWarehouseControlService>();

        #endregion

        return services;
    }
}
