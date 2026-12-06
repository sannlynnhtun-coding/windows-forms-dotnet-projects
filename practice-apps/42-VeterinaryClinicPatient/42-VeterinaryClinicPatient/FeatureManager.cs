using VeterinaryClinicPatient.Features.Healthcare.VeterinaryClinicPatient;
using VeterinaryClinicPatient.Shared.Database;

namespace VeterinaryClinicPatient;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<VeterinaryClinicPatientDatabase>();

        #endregion

        #region VeterinaryClinicPatient workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<VeterinaryClinicPatient.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<VeterinaryClinicPatient.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<VeterinaryClinicPatientForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<VeterinaryClinicPatientShowVeterinaryClinicPatientService>();

        services.AddTransient<VeterinaryClinicPatientTask>();

        services.AddTransient<VeterinaryClinicPatientExecuteVeterinaryClinicPatientService>();

        #endregion

        return services;
    }
}
