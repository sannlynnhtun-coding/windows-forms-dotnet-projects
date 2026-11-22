using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region Related declarations

public static class DeleteJobHistoryRegistration
{
    public static IServiceCollection AddDeleteJobHistoryFeature(this IServiceCollection services) => services.AddTransient<JobHistoryDeleteJobHistoryService>();
}

#endregion
