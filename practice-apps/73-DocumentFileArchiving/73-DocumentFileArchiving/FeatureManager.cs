using DocumentFileArchiving.Features.Enterprise.DocumentFileArchiving;
using DocumentFileArchiving.Shared.Database;

namespace DocumentFileArchiving;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<DocumentFileArchivingDatabase>();

        #endregion

        #region DocumentFileArchiving workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<DocumentFileArchiving.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<DocumentFileArchiving.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<DocumentFileArchivingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<DocumentFileArchivingShowDocumentFileArchivingService>();

        services.AddTransient<DocumentFileArchivingTask>();

        services.AddTransient<DocumentFileArchivingExecuteDocumentFileArchivingService>();

        #endregion

        return services;
    }
}
