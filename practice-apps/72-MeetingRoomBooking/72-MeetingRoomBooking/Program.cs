using MeetingRoomBooking.Features.Enterprise.MeetingRoomBooking;

namespace MeetingRoomBooking;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<MeetingRoomBookingForm>();
        Application.Run(form);
    }
}
