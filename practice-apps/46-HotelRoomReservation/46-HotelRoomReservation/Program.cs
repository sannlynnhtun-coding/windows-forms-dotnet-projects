using HotelRoomReservation.Features.Hospitality.HotelRoomReservation;

namespace HotelRoomReservation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HotelRoomReservationForm>();
        Application.Run(form);
    }
}
