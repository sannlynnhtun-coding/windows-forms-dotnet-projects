using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region Related declarations

public static class GetNextPayrollNumberRegistration
{
    public static IServiceCollection AddGetNextPayrollNumberFeature(this IServiceCollection services) => services.AddTransient<PayrollProcessingGetNextPayrollNumberService>();
}

#endregion
