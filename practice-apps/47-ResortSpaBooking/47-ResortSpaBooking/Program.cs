using ResortSpaBooking.Features.Hospitality.ResortSpaBooking;

namespace ResortSpaBooking;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ResortSpaBookingForm>();
        Application.Run(form);
    }
}
