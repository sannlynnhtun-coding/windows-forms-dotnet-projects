using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetEmployeeChoices;

#region Related declarations

public static class GetEmployeeChoicesRegistration
{
    public static IServiceCollection AddGetEmployeeChoicesFeature(this IServiceCollection services) => services.AddTransient<GetEmployeeChoicesService>();
}

#endregion
