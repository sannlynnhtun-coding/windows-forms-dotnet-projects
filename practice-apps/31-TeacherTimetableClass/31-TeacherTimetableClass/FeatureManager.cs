using TeacherTimetableClass.Features.Education.TeacherTimetableClass;
using TeacherTimetableClass.Shared.Database;

namespace TeacherTimetableClass;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<TeacherTimetableClassDatabase>();

        #endregion

        #region TeacherTimetableClass workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<TeacherTimetableClass.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<TeacherTimetableClass.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<TeacherTimetableClassForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<TeacherTimetableClassShowTeacherTimetableClassService>();

        services.AddTransient<TeacherTimetableClassTask>();

        services.AddTransient<TeacherTimetableClassExecuteTeacherTimetableClassService>();

        #endregion

        return services;
    }
}
