using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region Related declarations

public static class GetJobHistoryRegistration
{
    public static IServiceCollection AddGetJobHistoryFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.JobHistoryDetails>()
        .AddTransient<JobHistoryGetJobHistoryService>();
}

#endregion
