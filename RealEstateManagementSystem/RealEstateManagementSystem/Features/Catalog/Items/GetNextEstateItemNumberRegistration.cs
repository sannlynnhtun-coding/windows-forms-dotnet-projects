using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Items;

#region Related declarations

public static class GetNextEstateItemNumberRegistration
{
    public static IServiceCollection AddGetNextEstateItemNumberFeature(this IServiceCollection services) => services.AddTransient<ItemsGetNextEstateItemNumberService>();
}

#endregion
