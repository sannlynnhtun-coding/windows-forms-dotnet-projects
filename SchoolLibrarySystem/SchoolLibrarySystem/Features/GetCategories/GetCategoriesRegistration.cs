using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetCategories;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmCategories>()
        .AddTransient<GetCategoriesService>();
}

#endregion
