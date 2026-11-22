using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateAccountDetails;

#region Related declarations

public static class GetEstateAccountDetailsRegistration
{
    public static IServiceCollection AddGetEstateAccountDetailsFeature(this IServiceCollection services) => services.AddTransient<GetEstateAccountDetailsService>();
}

#endregion
