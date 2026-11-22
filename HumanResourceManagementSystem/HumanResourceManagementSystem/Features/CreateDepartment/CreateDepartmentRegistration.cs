using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreateDepartment;

#region Related declarations

public static class CreateDepartmentRegistration
{
    public static IServiceCollection AddCreateDepartmentFeature(this IServiceCollection services) => services.AddTransient<CreateDepartmentService>();
}

#endregion
