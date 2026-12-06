using SpaceInvadersJet.Features.Games.SpaceInvadersJet;
using SpaceInvadersJet.Shared.Database;

namespace SpaceInvadersJet;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SpaceInvadersJetDatabase>();

        #endregion

        #region SpaceInvadersJet workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SpaceInvadersJet.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SpaceInvadersJet.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SpaceInvadersJetForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<SpaceInvadersJetShowSpaceInvadersJetService>();

        services.AddTransient<SpaceInvadersJetTask>();

        services.AddTransient<SpaceInvadersJetExecuteSpaceInvadersJetService>();

        #endregion

        return services;
    }
}
