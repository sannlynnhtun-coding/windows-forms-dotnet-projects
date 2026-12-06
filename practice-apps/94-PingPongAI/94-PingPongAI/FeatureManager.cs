using PingPongAI.Features.Games.PingPongAI;
using PingPongAI.Shared.Database;

namespace PingPongAI;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PingPongAIDatabase>();

        #endregion

        #region PingPongAI workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<PingPongAI.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<PingPongAI.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<PingPongAIForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<PingPongAIShowPingPongAIService>();

        services.AddTransient<PingPongAITask>();

        services.AddTransient<PingPongAIExecutePingPongAIService>();

        #endregion

        return services;
    }
}
