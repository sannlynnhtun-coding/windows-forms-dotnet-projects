using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreateJobHistory;

#region Related declarations

public static class CreateJobHistoryRegistration
{
    public static IServiceCollection AddCreateJobHistoryFeature(this IServiceCollection services) => services.AddTransient<CreateJobHistoryService>();
}

#endregion
