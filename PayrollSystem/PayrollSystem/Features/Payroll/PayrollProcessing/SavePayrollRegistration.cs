using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region Related declarations

public static class SavePayrollRegistration
{
    public static IServiceCollection AddSavePayrollFeature(this IServiceCollection services) => services.AddTransient<PayrollProcessingSavePayrollService>();
}

#endregion
