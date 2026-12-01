using CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

namespace CustomerRelationshipManagement;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CustomerRelationshipManagementForm>();
        Application.Run(form);
    }
}
