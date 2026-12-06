using VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;
using VaccinationImmunizationTracker.Shared.Database;

namespace VaccinationImmunizationTracker;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<VaccinationImmunizationTrackerDatabase>();

        #endregion

        #region VaccinationImmunizationTracker workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<VaccinationImmunizationTracker.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<VaccinationImmunizationTracker.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<VaccinationImmunizationTrackerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<VaccinationImmunizationTrackerShowVaccinationImmunizationTrackerService>();

        services.AddTransient<VaccinationImmunizationTrackerTask>();

        services.AddTransient<VaccinationImmunizationTrackerExecuteVaccinationImmunizationTrackerService>();

        #endregion

        return services;
    }
}
