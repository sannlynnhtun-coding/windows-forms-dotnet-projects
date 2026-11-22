using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetCategories;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmCategories>()
        .AddTransient<GetCategoriesService>();
}

#endregion
