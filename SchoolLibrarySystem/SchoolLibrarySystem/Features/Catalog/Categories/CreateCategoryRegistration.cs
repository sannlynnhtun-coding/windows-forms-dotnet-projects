using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Catalog.Categories;

#region Related declarations

public static class CreateCategoryRegistration
{
    public static IServiceCollection AddCreateCategoryFeature(this IServiceCollection services) => services.AddTransient<CategoriesCreateCategoryService>();
}

#endregion
