using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.CalculatePayroll;

#region Related declarations

public static class CalculatePayrollRegistration
{
    public static IServiceCollection AddCalculatePayrollFeature(this IServiceCollection services) => services.AddTransient<CalculatePayrollService>();
}

#endregion
