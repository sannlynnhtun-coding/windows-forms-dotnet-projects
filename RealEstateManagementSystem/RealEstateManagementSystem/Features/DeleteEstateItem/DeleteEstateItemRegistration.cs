using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteEstateItem;

#region Related declarations

public static class DeleteEstateItemRegistration
{
    public static IServiceCollection AddDeleteEstateItemFeature(this IServiceCollection services) => services.AddTransient<DeleteEstateItemService>();
}

#endregion
