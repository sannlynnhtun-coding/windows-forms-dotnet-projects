using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateEstateItem;

#region Related declarations

public static class CreateEstateItemRegistration
{
    public static IServiceCollection AddCreateEstateItemFeature(this IServiceCollection services) => services.AddTransient<CreateEstateItemService>();
}

#endregion
