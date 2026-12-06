using HealthInsuranceClaim.Features.Healthcare.HealthInsuranceClaim;
using HealthInsuranceClaim.Shared.Database;

namespace HealthInsuranceClaim;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HealthInsuranceClaimDatabase>();

        #endregion

        #region HealthInsuranceClaim workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<HealthInsuranceClaim.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HealthInsuranceClaim.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<HealthInsuranceClaimForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<HealthInsuranceClaimShowHealthInsuranceClaimService>();

        services.AddTransient<HealthInsuranceClaimTask>();

        services.AddTransient<HealthInsuranceClaimExecuteHealthInsuranceClaimService>();

        #endregion

        return services;
    }
}
