using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Departments;

#region Related declarations

public static class DeleteDepartmentRegistration
{
    public static IServiceCollection AddDeleteDepartmentFeature(this IServiceCollection services) => services.AddTransient<DepartmentsDeleteDepartmentService>();
}

#endregion
