using UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;
using UniversityDormitoryHostel.Shared.Database;

namespace UniversityDormitoryHostel;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<UniversityDormitoryHostelDatabase>();

        #endregion

        #region UniversityDormitoryHostel workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<UniversityDormitoryHostel.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<UniversityDormitoryHostel.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<UniversityDormitoryHostelForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<UniversityDormitoryHostelShowUniversityDormitoryHostelService>();

        services.AddTransient<UniversityDormitoryHostelTask>();

        services.AddTransient<UniversityDormitoryHostelExecuteUniversityDormitoryHostelService>();

        #endregion

        return services;
    }
}
