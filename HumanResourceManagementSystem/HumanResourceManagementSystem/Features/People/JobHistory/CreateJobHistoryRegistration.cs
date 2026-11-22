using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region Related declarations

public static class CreateJobHistoryRegistration
{
    public static IServiceCollection AddCreateJobHistoryFeature(this IServiceCollection services) => services.AddTransient<JobHistoryCreateJobHistoryService>();
}

#endregion
