using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetEmployees;

#region Related declarations

public static class GetEmployeesRegistration
{
    public static IServiceCollection AddGetEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmListofEmployee>()
        .AddTransient<GetEmployeesService>();
}

#endregion
