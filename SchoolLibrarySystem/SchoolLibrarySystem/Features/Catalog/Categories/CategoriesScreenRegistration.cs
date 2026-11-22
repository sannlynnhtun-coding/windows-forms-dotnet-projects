using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrarySystem.Features.Catalog.Categories;

#region Related declarations

public static class CategoriesScreenRegistration
{
    public static IServiceCollection AddCategoriesScreen(this IServiceCollection services) => services.AddTransient<SchoolLibrarySystem.frmCategories>();
}

#endregion
