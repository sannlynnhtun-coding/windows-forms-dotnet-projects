using LibraryManagementBook.Features.Education.LibraryManagementBook;

namespace LibraryManagementBook;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LibraryManagementBookForm>();
        Application.Run(form);
    }
}
