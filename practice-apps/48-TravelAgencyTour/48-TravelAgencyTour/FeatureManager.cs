using TravelAgencyTour.Features.Hospitality.TravelAgencyTour;
using TravelAgencyTour.Shared.Database;

namespace TravelAgencyTour;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<TravelAgencyTourDatabase>();

        #endregion

        #region TravelAgencyTour workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<TravelAgencyTour.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<TravelAgencyTour.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<TravelAgencyTourForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<TravelAgencyTourShowTravelAgencyTourService>();

        services.AddTransient<TravelAgencyTourTask>();

        services.AddTransient<TravelAgencyTourExecuteTravelAgencyTourService>();

        #endregion

        return services;
    }
}
