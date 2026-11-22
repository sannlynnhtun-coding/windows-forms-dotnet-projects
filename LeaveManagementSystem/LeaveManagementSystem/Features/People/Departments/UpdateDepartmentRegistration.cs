using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Departments;

#region Related declarations

public static class UpdateDepartmentRegistration
{
    public static IServiceCollection AddUpdateDepartmentFeature(this IServiceCollection services) => services.AddTransient<DepartmentsUpdateDepartmentService>();
}

#endregion
