using VisitorGatePass.Features.Enterprise.VisitorGatePass;
using VisitorGatePass.Shared.Database;

namespace VisitorGatePass;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<VisitorGatePassDatabase>();

        #endregion

        #region VisitorGatePass workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<VisitorGatePass.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<VisitorGatePass.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<VisitorGatePassForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<VisitorGatePassShowVisitorGatePassService>();

        services.AddTransient<VisitorGatePassTask>();

        services.AddTransient<VisitorGatePassExecuteVisitorGatePassService>();

        #endregion

        return services;
    }
}
