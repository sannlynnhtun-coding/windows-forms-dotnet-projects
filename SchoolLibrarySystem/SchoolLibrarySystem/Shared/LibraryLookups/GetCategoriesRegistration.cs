using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Shared.LibraryLookups;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services

        .AddTransient<LibraryLookupsGetCategoriesService>();
}

#endregion
