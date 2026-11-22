using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region Related declarations

public static class CalculatePayrollRegistration
{
    public static IServiceCollection AddCalculatePayrollFeature(this IServiceCollection services) => services.AddTransient<PayrollProcessingCalculatePayrollService>();
}

#endregion
