using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Catalog.Categories;

#region Related declarations

public static class UpdateCategoryRegistration
{
    public static IServiceCollection AddUpdateCategoryFeature(this IServiceCollection services) => services.AddTransient<CategoriesUpdateCategoryService>();
}

#endregion
