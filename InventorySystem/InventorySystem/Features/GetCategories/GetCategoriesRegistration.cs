using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetCategories;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmSettings>()
        .AddTransient<GetCategoriesService>();
}

#endregion
