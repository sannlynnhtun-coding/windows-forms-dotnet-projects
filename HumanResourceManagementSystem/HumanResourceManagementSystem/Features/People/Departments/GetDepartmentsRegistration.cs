using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Departments;

#region Related declarations

public static class GetDepartmentsRegistration
{
    public static IServiceCollection AddGetDepartmentsFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.DepartmentDetails>()
        .AddTransient<DepartmentsGetDepartmentsService>();
}

#endregion
