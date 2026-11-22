using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetUsers;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmUser>()
        .AddTransient<GetUsersService>();
}

#endregion
