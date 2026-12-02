using HospitalPatientManagement.Features.Healthcare.HospitalPatientManagement;
using HospitalPatientManagement.Shared.Database;

namespace HospitalPatientManagement;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HospitalPatientManagementDatabase>();

        #endregion

        #region HospitalPatientManagement workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<HospitalPatientManagementForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<HospitalPatientManagementShowHospitalPatientManagementService>();
        services.AddTransient<HospitalPatientManagementTask>();
        services.AddTransient<HospitalPatientManagementExecuteHospitalPatientManagementService>();

        #endregion

        return services;
    }
}
