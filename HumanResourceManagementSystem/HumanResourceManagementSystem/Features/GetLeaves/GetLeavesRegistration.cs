using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetLeaves;

#region Related declarations

public static class GetLeavesRegistration
{
    public static IServiceCollection AddGetLeavesFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Leave_Details>()
        .AddTransient<GetLeavesService>();
}

#endregion
