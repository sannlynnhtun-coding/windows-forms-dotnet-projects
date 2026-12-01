using CinemaTicketSeat.Features.Hospitality.CinemaTicketSeat;

namespace CinemaTicketSeat;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CinemaTicketSeatForm>();
        Application.Run(form);
    }
}
