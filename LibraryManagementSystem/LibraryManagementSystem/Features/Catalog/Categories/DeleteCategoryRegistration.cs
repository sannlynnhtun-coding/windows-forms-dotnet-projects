using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Catalog.Categories;

#region Related declarations

public static class DeleteCategoryRegistration
{
    public static IServiceCollection AddDeleteCategoryFeature(this IServiceCollection services) => services.AddTransient<CategoriesDeleteCategoryService>();
}

#endregion
