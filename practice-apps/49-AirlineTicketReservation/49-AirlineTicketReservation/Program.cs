using AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;

namespace AirlineTicketReservation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AirlineTicketReservationForm>();
        Application.Run(form);
    }
}
