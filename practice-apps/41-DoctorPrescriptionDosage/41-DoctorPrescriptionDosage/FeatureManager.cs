using DoctorPrescriptionDosage.Features.Healthcare.DoctorPrescriptionDosage;
using DoctorPrescriptionDosage.Shared.Database;

namespace DoctorPrescriptionDosage;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<DoctorPrescriptionDosageDatabase>();

        #endregion

        #region DoctorPrescriptionDosage workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<DoctorPrescriptionDosage.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<DoctorPrescriptionDosage.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<DoctorPrescriptionDosageForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<DoctorPrescriptionDosageShowDoctorPrescriptionDosageService>();

        services.AddTransient<DoctorPrescriptionDosageTask>();

        services.AddTransient<DoctorPrescriptionDosageExecuteDoctorPrescriptionDosageService>();

        #endregion

        return services;
    }
}
