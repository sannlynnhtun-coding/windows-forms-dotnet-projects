using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region Related declarations

public static class GetPayrollEmployeeRegistration
{
    public static IServiceCollection AddGetPayrollEmployeeFeature(this IServiceCollection services) => services.AddTransient<PayrollProcessingGetPayrollEmployeeService>();
}

#endregion
