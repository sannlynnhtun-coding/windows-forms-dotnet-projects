using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateEstateItem;

#region Related declarations

public static class UpdateEstateItemRegistration
{
    public static IServiceCollection AddUpdateEstateItemFeature(this IServiceCollection services) => services.AddTransient<UpdateEstateItemService>();
}

#endregion
