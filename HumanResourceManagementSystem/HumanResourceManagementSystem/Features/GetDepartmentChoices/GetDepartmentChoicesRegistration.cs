using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetDepartmentChoices;

#region Related declarations

public static class GetDepartmentChoicesRegistration
{
    public static IServiceCollection AddGetDepartmentChoicesFeature(this IServiceCollection services) => services.AddTransient<GetDepartmentChoicesService>();
}

#endregion
