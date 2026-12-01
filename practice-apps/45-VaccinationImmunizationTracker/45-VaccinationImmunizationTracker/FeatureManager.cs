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

        services.AddTransient<VaccinationImmunizationTrackerForm>();
        services.AddTransient<VaccinationImmunizationTrackerShowVaccinationImmunizationTrackerService>();
        services.AddTransient<VaccinationImmunizationTrackerTask>();
        services.AddTransient<VaccinationImmunizationTrackerExecuteVaccinationImmunizationTrackerService>();

        #endregion

        return services;
    }
}
