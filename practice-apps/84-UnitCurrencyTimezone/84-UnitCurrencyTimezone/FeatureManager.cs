using UnitCurrencyTimezone.Features.Utilities.UnitCurrencyTimezone;
using UnitCurrencyTimezone.Shared.Database;

namespace UnitCurrencyTimezone;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<UnitCurrencyTimezoneDatabase>();

        #endregion

        #region UnitCurrencyTimezone workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<UnitCurrencyTimezone.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<UnitCurrencyTimezone.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<UnitCurrencyTimezoneForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<UnitCurrencyTimezoneShowUnitCurrencyTimezoneService>();

        services.AddTransient<UnitCurrencyTimezoneTask>();

        services.AddTransient<UnitCurrencyTimezoneExecuteUnitCurrencyTimezoneService>();

        #endregion

        return services;
    }
}
