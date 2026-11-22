using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Departments;

#region Related declarations

public static class DeleteDepartmentRegistration
{
    public static IServiceCollection AddDeleteDepartmentFeature(this IServiceCollection services) => services.AddTransient<DepartmentsDeleteDepartmentService>();
}

#endregion
