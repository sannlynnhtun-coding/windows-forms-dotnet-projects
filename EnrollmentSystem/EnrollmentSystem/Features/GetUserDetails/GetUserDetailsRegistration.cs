using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetUserDetails;

#region Related declarations

public static class GetUserDetailsRegistration
{
    public static IServiceCollection AddGetUserDetailsFeature(this IServiceCollection services) => services.AddTransient<GetUserDetailsService>();
}

#endregion
