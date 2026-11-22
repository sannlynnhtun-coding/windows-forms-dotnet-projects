using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Shared.LibraryLookups;

#region Related declarations

public static class GetBorrowerDetailsRegistration
{
    public static IServiceCollection AddGetBorrowerDetailsFeature(this IServiceCollection services) => services.AddTransient<LibraryLookupsGetBorrowerDetailsService>();
}

#endregion
