using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.UpdateJobHistory;

#region Related declarations

public static class UpdateJobHistoryRegistration
{
    public static IServiceCollection AddUpdateJobHistoryFeature(this IServiceCollection services) => services.AddTransient<UpdateJobHistoryService>();
}

#endregion
