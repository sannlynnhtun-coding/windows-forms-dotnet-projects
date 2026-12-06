using SchoolManagement.Features.Education.SchoolManagement;
using SchoolManagement.Shared.Database;

namespace SchoolManagement;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SchoolManagementDatabase>();

        #endregion

        #region SchoolManagement workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SchoolManagement.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SchoolManagement.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SchoolManagementForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<SchoolManagementShowSchoolManagementService>();

        services.AddTransient<SchoolManagementTask>();

        services.AddTransient<SchoolManagementExecuteSchoolManagementService>();

        #endregion

        return services;
    }
}
