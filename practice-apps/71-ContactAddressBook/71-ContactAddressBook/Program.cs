using ContactAddressBook.Features.Enterprise.ContactAddressBook;

namespace ContactAddressBook;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ContactAddressBookForm>();
        Application.Run(form);
    }
}
