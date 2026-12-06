using GymFitnessClub.Features.Hospitality.GymFitnessClub;
using GymFitnessClub.Shared.Database;

namespace GymFitnessClub;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<GymFitnessClubDatabase>();

        #endregion

        #region GymFitnessClub workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<GymFitnessClub.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<GymFitnessClub.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<GymFitnessClubForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<GymFitnessClubShowGymFitnessClubService>();

        services.AddTransient<GymFitnessClubTask>();

        services.AddTransient<GymFitnessClubExecuteGymFitnessClubService>();

        #endregion

        return services;
    }
}
