using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateItemDetails;

#region Related declarations

public static class GetEstateItemDetailsRegistration
{
    public static IServiceCollection AddGetEstateItemDetailsFeature(this IServiceCollection services) => services.AddTransient<GetEstateItemDetailsService>();
}

#endregion
