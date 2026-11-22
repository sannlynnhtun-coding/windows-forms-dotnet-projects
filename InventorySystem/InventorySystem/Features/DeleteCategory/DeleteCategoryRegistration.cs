using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.DeleteCategory;

#region Related declarations

public static class DeleteCategoryRegistration
{
    public static IServiceCollection AddDeleteCategoryFeature(this IServiceCollection services) => services.AddTransient<DeleteCategoryService>();
}

#endregion
