using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Features.Catalog.Categories;

#region Related declarations

public static class CategoriesScreenRegistration
{
    public static IServiceCollection AddCategoriesScreen(this IServiceCollection services) => services.AddTransient<LibraryManagementSystem.frmCategories>();
}

#endregion
