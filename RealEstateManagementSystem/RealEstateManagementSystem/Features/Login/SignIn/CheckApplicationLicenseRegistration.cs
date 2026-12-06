using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Security.SignIn;

#region Related declarations

public static class CheckApplicationLicenseRegistration
{
    public static IServiceCollection AddCheckApplicationLicenseFeature(this IServiceCollection services) => services.AddTransient<SignInCheckApplicationLicenseService>();
}

#endregion
