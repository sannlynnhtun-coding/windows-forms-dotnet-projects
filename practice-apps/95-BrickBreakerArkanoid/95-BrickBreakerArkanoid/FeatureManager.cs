using BrickBreakerArkanoid.Features.Games.BrickBreakerArkanoid;
using BrickBreakerArkanoid.Shared.Database;

namespace BrickBreakerArkanoid;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BrickBreakerArkanoidDatabase>();

        #endregion

        #region BrickBreakerArkanoid workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BrickBreakerArkanoid.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BrickBreakerArkanoid.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BrickBreakerArkanoidForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<BrickBreakerArkanoidShowBrickBreakerArkanoidService>();

        services.AddTransient<BrickBreakerArkanoidTask>();

        services.AddTransient<BrickBreakerArkanoidExecuteBrickBreakerArkanoidService>();

        #endregion

        return services;
    }
}
