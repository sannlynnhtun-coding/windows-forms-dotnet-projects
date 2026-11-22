using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetJobHistory;

#region Related declarations

public static class GetJobHistoryRegistration
{
    public static IServiceCollection AddGetJobHistoryFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.JobHistoryDetails>()
        .AddTransient<GetJobHistoryService>();
}

#endregion
