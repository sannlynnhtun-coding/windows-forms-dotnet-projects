using DentalClinicAppointment.Features.Healthcare.DentalClinicAppointment;

namespace DentalClinicAppointment;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<DentalClinicAppointmentForm>();
        Application.Run(form);
    }
}
