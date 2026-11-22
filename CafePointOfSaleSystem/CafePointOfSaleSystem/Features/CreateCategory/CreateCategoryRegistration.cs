using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.CreateCategory;

#region Related declarations

public static class CreateCategoryRegistration
{
    public static IServiceCollection AddCreateCategoryFeature(this IServiceCollection services) => services.AddTransient<CreateCategoryService>();
}

#endregion
