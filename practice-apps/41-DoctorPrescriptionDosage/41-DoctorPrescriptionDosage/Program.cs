using DoctorPrescriptionDosage.Features.Healthcare.DoctorPrescriptionDosage;

namespace DoctorPrescriptionDosage;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<DoctorPrescriptionDosageForm>();
        Application.Run(form);
    }
}
