using UniversityCourseRegistration.Features.Education.UniversityCourseRegistration;
using UniversityCourseRegistration.Shared.Database;

namespace UniversityCourseRegistration;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<UniversityCourseRegistrationDatabase>();

        #endregion

        #region UniversityCourseRegistration workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<UniversityCourseRegistration.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<UniversityCourseRegistration.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<UniversityCourseRegistrationForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<UniversityCourseRegistrationShowUniversityCourseRegistrationService>();

        services.AddTransient<UniversityCourseRegistrationTask>();

        services.AddTransient<UniversityCourseRegistrationExecuteUniversityCourseRegistrationService>();

        #endregion

        return services;
    }
}
