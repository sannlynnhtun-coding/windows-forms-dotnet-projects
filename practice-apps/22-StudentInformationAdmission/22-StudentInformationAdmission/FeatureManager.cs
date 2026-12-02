using StudentInformationAdmission.Features.Education.StudentInformationAdmission;
using StudentInformationAdmission.Shared.Database;

namespace StudentInformationAdmission;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<StudentInformationAdmissionDatabase>();

        #endregion

        #region StudentInformationAdmission workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<StudentInformationAdmissionForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<StudentInformationAdmissionShowStudentInformationAdmissionService>();
        services.AddTransient<StudentInformationAdmissionTask>();
        services.AddTransient<StudentInformationAdmissionExecuteStudentInformationAdmissionService>();

        #endregion

        return services;
    }
}
