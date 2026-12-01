using HospitalPatientManagement.Features.Healthcare.HospitalPatientManagement;

namespace HospitalPatientManagement;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HospitalPatientManagementForm>();
        Application.Run(form);
    }
}
