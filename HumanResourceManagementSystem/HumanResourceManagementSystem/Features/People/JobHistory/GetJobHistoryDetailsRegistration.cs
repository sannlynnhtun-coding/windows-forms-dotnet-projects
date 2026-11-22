using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region Related declarations

public static class GetJobHistoryDetailsRegistration
{
    public static IServiceCollection AddGetJobHistoryDetailsFeature(this IServiceCollection services) => services.AddTransient<JobHistoryGetJobHistoryDetailsService>();
}

#endregion
