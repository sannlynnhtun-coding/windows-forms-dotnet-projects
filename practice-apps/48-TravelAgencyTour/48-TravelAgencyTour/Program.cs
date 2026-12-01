using TravelAgencyTour.Features.Hospitality.TravelAgencyTour;

namespace TravelAgencyTour;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<TravelAgencyTourForm>();
        Application.Run(form);
    }
}
