using StudentAttendanceTracker.Features.Education.StudentAttendanceTracker;
using StudentAttendanceTracker.Shared.Database;

namespace StudentAttendanceTracker;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<StudentAttendanceTrackerDatabase>();

        #endregion

        #region StudentAttendanceTracker workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<StudentAttendanceTracker.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<StudentAttendanceTracker.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<StudentAttendanceTrackerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<StudentAttendanceTrackerShowStudentAttendanceTrackerService>();

        services.AddTransient<StudentAttendanceTrackerTask>();

        services.AddTransient<StudentAttendanceTrackerExecuteStudentAttendanceTrackerService>();

        #endregion

        return services;
    }
}
