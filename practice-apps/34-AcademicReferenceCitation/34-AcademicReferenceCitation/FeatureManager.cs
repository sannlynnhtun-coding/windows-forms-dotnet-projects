using AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;
using AcademicReferenceCitation.Shared.Database;

namespace AcademicReferenceCitation;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AcademicReferenceCitationDatabase>();

        #endregion

        #region AcademicReferenceCitation workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<AcademicReferenceCitation.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<AcademicReferenceCitation.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<AcademicReferenceCitationForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<AcademicReferenceCitationShowAcademicReferenceCitationService>();

        services.AddTransient<AcademicReferenceCitationTask>();

        services.AddTransient<AcademicReferenceCitationExecuteAcademicReferenceCitationService>();

        #endregion

        return services;
    }
}
