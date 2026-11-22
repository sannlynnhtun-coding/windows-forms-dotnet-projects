using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.GetPayrollEmployee;

#region Related declarations

public static class GetPayrollEmployeeRegistration
{
    public static IServiceCollection AddGetPayrollEmployeeFeature(this IServiceCollection services) => services.AddTransient<GetPayrollEmployeeService>();
}

#endregion
