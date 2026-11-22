using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class GetEmployeePayDetailsRegistration
{
    public static IServiceCollection AddGetEmployeePayDetailsFeature(this IServiceCollection services) => services.AddTransient<PaymentsGetEmployeePayDetailsService>();
}

#endregion
