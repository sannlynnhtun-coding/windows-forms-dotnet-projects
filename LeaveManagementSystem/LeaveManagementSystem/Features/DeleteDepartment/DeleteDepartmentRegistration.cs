using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.DeleteDepartment;

#region Related declarations

public static class DeleteDepartmentRegistration
{
    public static IServiceCollection AddDeleteDepartmentFeature(this IServiceCollection services) => services.AddTransient<DeleteDepartmentService>();
}

#endregion
