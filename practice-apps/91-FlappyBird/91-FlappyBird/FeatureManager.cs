using FlappyBird.Features.Games.FlappyBird;
using FlappyBird.Shared.Database;

namespace FlappyBird;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<FlappyBirdDatabase>();

        #endregion

        #region FlappyBird workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<FlappyBird.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<FlappyBird.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<FlappyBirdForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<FlappyBirdShowFlappyBirdService>();

        services.AddTransient<FlappyBirdTask>();

        services.AddTransient<FlappyBirdExecuteFlappyBirdService>();

        #endregion

        return services;
    }
}
