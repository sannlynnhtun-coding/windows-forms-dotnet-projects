using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Administration.Users;

#region Related declarations

public static class GetNextUserNumberRegistration
{
    public static IServiceCollection AddGetNextUserNumberFeature(this IServiceCollection services) => services.AddTransient<UsersGetNextUserNumberService>();
}

#endregion
