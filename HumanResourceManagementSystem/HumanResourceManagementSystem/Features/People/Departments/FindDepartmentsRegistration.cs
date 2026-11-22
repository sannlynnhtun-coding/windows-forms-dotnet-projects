using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Departments;

#region Related declarations

public static class FindDepartmentsRegistration
{
    public static IServiceCollection AddFindDepartmentsFeature(this IServiceCollection services) => services.AddTransient<DepartmentsFindDepartmentsService>();
}

#endregion
