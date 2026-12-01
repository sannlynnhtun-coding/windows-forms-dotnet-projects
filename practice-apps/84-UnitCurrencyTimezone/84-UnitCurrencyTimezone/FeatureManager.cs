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

        services.AddTransient<UnitCurrencyTimezoneForm>();
        services.AddTransient<UnitCurrencyTimezoneShowUnitCurrencyTimezoneService>();
        services.AddTransient<UnitCurrencyTimezoneTask>();
        services.AddTransient<UnitCurrencyTimezoneExecuteUnitCurrencyTimezoneService>();

        #endregion

        return services;
    }
}
