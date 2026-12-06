using LaundryDryCleaning.Features.Hospitality.LaundryDryCleaning;
using LaundryDryCleaning.Shared.Database;

namespace LaundryDryCleaning;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LaundryDryCleaningDatabase>();

        #endregion

        #region LaundryDryCleaning workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<LaundryDryCleaning.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<LaundryDryCleaning.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<LaundryDryCleaningForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<LaundryDryCleaningShowLaundryDryCleaningService>();

        services.AddTransient<LaundryDryCleaningTask>();

        services.AddTransient<LaundryDryCleaningExecuteLaundryDryCleaningService>();

        #endregion

        return services;
    }
}
