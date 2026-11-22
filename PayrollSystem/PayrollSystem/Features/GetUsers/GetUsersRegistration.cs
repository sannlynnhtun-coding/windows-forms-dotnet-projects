using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.GetUsers;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<PayrollSystem.frm_user>()
        .AddTransient<GetUsersService>();
}

#endregion
