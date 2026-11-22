using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Departments;

#region Related declarations

public static class CreateDepartmentRegistration
{
    public static IServiceCollection AddCreateDepartmentFeature(this IServiceCollection services) => services.AddTransient<DepartmentsCreateDepartmentService>();
}

#endregion
