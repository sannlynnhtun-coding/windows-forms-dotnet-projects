using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetJobHistoryDetails;

#region Related declarations

public static class GetJobHistoryDetailsRegistration
{
    public static IServiceCollection AddGetJobHistoryDetailsFeature(this IServiceCollection services) => services.AddTransient<GetJobHistoryDetailsService>();
}

#endregion
