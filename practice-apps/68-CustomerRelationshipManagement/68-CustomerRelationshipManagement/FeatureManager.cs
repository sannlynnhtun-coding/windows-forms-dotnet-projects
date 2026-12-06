using CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;
using CustomerRelationshipManagement.Shared.Database;

namespace CustomerRelationshipManagement;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CustomerRelationshipManagementDatabase>();

        #endregion

        #region CustomerRelationshipManagement workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<CustomerRelationshipManagement.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<CustomerRelationshipManagement.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<CustomerRelationshipManagementForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<CustomerRelationshipManagementShowCustomerRelationshipManagementService>();

        services.AddTransient<CustomerRelationshipManagementTask>();

        services.AddTransient<CustomerRelationshipManagementExecuteCustomerRelationshipManagementService>();

        #endregion

        return services;
    }
}
