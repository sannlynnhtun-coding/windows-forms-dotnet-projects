using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Departments;

#region Related declarations

public static class GetDepartmentDetailsRegistration
{
    public static IServiceCollection AddGetDepartmentDetailsFeature(this IServiceCollection services) => services.AddTransient<DepartmentsGetDepartmentDetailsService>();
}

#endregion
