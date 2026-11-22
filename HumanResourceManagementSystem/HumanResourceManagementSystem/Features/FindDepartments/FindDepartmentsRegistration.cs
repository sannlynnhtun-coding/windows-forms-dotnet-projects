using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.FindDepartments;

#region Related declarations

public static class FindDepartmentsRegistration
{
    public static IServiceCollection AddFindDepartmentsFeature(this IServiceCollection services) => services.AddTransient<FindDepartmentsService>();
}

#endregion
