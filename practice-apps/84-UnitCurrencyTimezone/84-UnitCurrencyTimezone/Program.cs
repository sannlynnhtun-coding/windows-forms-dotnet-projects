using UnitCurrencyTimezone.Features.Utilities.UnitCurrencyTimezone;

namespace UnitCurrencyTimezone;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<UnitCurrencyTimezoneForm>();
        Application.Run(form);
    }
}
