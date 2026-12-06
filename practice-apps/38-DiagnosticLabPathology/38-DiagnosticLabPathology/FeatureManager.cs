using DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;
using DiagnosticLabPathology.Shared.Database;

namespace DiagnosticLabPathology;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<DiagnosticLabPathologyDatabase>();

        #endregion

        #region DiagnosticLabPathology workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<DiagnosticLabPathology.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<DiagnosticLabPathology.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<DiagnosticLabPathologyForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<DiagnosticLabPathologyShowDiagnosticLabPathologyService>();

        services.AddTransient<DiagnosticLabPathologyTask>();

        services.AddTransient<DiagnosticLabPathologyExecuteDiagnosticLabPathologyService>();

        #endregion

        return services;
    }
}
