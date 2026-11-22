using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region Related declarations

public static class UpdateJobHistoryRegistration
{
    public static IServiceCollection AddUpdateJobHistoryFeature(this IServiceCollection services) => services.AddTransient<JobHistoryUpdateJobHistoryService>();
}

#endregion
