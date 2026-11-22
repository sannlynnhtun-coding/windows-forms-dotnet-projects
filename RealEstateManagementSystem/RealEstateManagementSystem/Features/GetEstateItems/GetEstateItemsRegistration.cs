using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateItems;

#region Related declarations

public static class GetEstateItemsRegistration
{
    public static IServiceCollection AddGetEstateItemsFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PRODUCTCREATION>()
        .AddTransient<GetEstateItemsService>();
}

#endregion
