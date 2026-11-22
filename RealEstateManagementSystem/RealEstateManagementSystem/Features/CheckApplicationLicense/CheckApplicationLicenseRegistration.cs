using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CheckApplicationLicense;

#region Related declarations

public static class CheckApplicationLicenseRegistration
{
    public static IServiceCollection AddCheckApplicationLicenseFeature(this IServiceCollection services) => services.AddTransient<CheckApplicationLicenseService>();
}

#endregion
