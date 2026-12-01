using VeterinaryClinicPatient.Features.Healthcare.VeterinaryClinicPatient;

namespace VeterinaryClinicPatient;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<VeterinaryClinicPatientForm>();
        Application.Run(form);
    }
}
