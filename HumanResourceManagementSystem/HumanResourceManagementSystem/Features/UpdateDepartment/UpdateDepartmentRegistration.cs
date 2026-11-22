using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.UpdateDepartment;

#region Related declarations

public static class UpdateDepartmentRegistration
{
    public static IServiceCollection AddUpdateDepartmentFeature(this IServiceCollection services) => services.AddTransient<UpdateDepartmentService>();
}

#endregion
