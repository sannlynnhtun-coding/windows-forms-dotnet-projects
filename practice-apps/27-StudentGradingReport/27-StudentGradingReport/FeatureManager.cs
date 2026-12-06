using StudentGradingReport.Features.Education.StudentGradingReport;
using StudentGradingReport.Shared.Database;

namespace StudentGradingReport;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<StudentGradingReportDatabase>();

        #endregion

        #region StudentGradingReport workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<StudentGradingReport.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<StudentGradingReport.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<StudentGradingReportForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<StudentGradingReportShowStudentGradingReportService>();

        services.AddTransient<StudentGradingReportTask>();

        services.AddTransient<StudentGradingReportExecuteStudentGradingReportService>();

        #endregion

        return services;
    }
}
