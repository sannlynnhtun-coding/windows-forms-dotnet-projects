using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetNextLeaveNumber;

#region Related declarations

public static class GetNextLeaveNumberRegistration
{
    public static IServiceCollection AddGetNextLeaveNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextLeaveNumberService>();
}

#endregion
