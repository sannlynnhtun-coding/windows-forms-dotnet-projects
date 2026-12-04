using RestaurantPos.Features.Business.RestaurantPos;

namespace RestaurantPos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        Application.ThreadException += (_, args) =>
        {
            Trace.TraceError("Restaurant UI operation failed: {0}", args.Exception.GetType().Name);

            MessageBox.Show(
                "The operation could not be completed. Refresh the screen and check database access. No success is assumed.",
                "Bistro POS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        var services = new ServiceCollection();

        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LoginForm>();

        Application.Run(form);
    }
}
