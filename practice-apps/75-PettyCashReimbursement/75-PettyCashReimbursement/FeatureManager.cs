using PettyCashReimbursement.Features.Enterprise.PettyCashReimbursement;
using PettyCashReimbursement.Shared.Database;

namespace PettyCashReimbursement;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PettyCashReimbursementDatabase>();

        #endregion

        #region PettyCashReimbursement workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<PettyCashReimbursement.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<PettyCashReimbursement.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<PettyCashReimbursementForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<PettyCashReimbursementShowPettyCashReimbursementService>();

        services.AddTransient<PettyCashReimbursementTask>();

        services.AddTransient<PettyCashReimbursementExecutePettyCashReimbursementService>();

        #endregion

        return services;
    }
}
