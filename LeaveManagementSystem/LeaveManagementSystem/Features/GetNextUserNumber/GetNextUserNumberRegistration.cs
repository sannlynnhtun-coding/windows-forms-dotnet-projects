using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetNextUserNumber;

#region Related declarations

public static class GetNextUserNumberRegistration
{
    public static IServiceCollection AddGetNextUserNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextUserNumberService>();
}

#endregion
