using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBookDetails;

#region Related declarations

public static class GetBookDetailsRegistration
{
    public static IServiceCollection AddGetBookDetailsFeature(this IServiceCollection services) => services.AddTransient<GetBookDetailsService>();
}

#endregion
