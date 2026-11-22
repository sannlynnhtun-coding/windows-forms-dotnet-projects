using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Shared.LibraryLookups;

#region Related declarations

public static class GetBookDetailsRegistration
{
    public static IServiceCollection AddGetBookDetailsFeature(this IServiceCollection services) => services.AddTransient<LibraryLookupsGetBookDetailsService>();
}

#endregion
