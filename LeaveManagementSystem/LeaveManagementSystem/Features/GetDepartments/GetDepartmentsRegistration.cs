using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetDepartments;

#region Related declarations

public static class GetDepartmentsRegistration
{
    public static IServiceCollection AddGetDepartmentsFeature(this IServiceCollection services) => services.AddTransient<GetDepartmentsService>();
}

#endregion
