using ScholarshipFinancialAid.Features.Education.ScholarshipFinancialAid;
using ScholarshipFinancialAid.Shared.Database;

namespace ScholarshipFinancialAid;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ScholarshipFinancialAidDatabase>();

        #endregion

        #region ScholarshipFinancialAid workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ScholarshipFinancialAid.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ScholarshipFinancialAid.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ScholarshipFinancialAidForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ScholarshipFinancialAidShowScholarshipFinancialAidService>();

        services.AddTransient<ScholarshipFinancialAidTask>();

        services.AddTransient<ScholarshipFinancialAidExecuteScholarshipFinancialAidService>();

        #endregion

        return services;
    }
}
