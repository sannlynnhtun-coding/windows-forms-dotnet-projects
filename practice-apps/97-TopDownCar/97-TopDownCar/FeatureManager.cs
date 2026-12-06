using TopDownCar.Features.Games.TopDownCar;
using TopDownCar.Shared.Database;

namespace TopDownCar;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<TopDownCarDatabase>();

        #endregion

        #region TopDownCar workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<TopDownCar.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<TopDownCar.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<TopDownCarForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<TopDownCarShowTopDownCarService>();

        services.AddTransient<TopDownCarTask>();

        services.AddTransient<TopDownCarExecuteTopDownCarService>();

        #endregion

        return services;
    }
}
