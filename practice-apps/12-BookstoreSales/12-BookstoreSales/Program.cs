using BookstoreSales.Features.Business.BookstoreSales;

namespace BookstoreSales;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BookstoreSalesForm>();
        Application.Run(form);
    }
}
