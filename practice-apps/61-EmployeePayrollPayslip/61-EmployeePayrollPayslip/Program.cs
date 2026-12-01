using EmployeePayrollPayslip.Features.Enterprise.EmployeePayrollPayslip;

namespace EmployeePayrollPayslip;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<EmployeePayrollPayslipForm>();
        Application.Run(form);
    }
}
