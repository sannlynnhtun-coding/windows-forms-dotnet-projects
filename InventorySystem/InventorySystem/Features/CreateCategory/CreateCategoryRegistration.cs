using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.CreateCategory;

#region Related declarations

public static class CreateCategoryRegistration
{
    public static IServiceCollection AddCreateCategoryFeature(this IServiceCollection services) => services.AddTransient<CreateCategoryService>();
}

#endregion
