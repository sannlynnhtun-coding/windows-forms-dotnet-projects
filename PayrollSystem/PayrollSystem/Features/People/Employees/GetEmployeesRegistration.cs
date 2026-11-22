using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.People.Employees;

#region Related declarations

public static class GetEmployeesRegistration
{
    public static IServiceCollection AddGetEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<PayrollSystem.frm_Employees>()
        .AddTransient<EmployeesGetEmployeesService>();
}

#endregion
