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

        services.AddTransient<StudentGradingReportForm>();
        services.AddTransient<StudentGradingReportShowStudentGradingReportService>();
        services.AddTransient<StudentGradingReportTask>();
        services.AddTransient<StudentGradingReportExecuteStudentGradingReportService>();

        #endregion

        return services;
    }
}
