using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.FindLeaves;

#region Related declarations

public static class FindLeavesRegistration
{
    public static IServiceCollection AddFindLeavesFeature(this IServiceCollection services) => services.AddTransient<FindLeavesService>();
}

#endregion
