using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Shared.EmploymentLookups;

#region Related declarations

public static class GetDepartmentsRegistration
{
    public static IServiceCollection AddGetDepartmentsFeature(this IServiceCollection services) => services.AddTransient<EmploymentLookupsGetDepartmentsService>();
}

#endregion
