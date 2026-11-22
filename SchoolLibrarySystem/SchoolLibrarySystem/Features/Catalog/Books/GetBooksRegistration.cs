using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Catalog.Books;

#region Related declarations

public static class GetBooksRegistration
{
    public static IServiceCollection AddGetBooksFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmBooks>()
        .AddTransient<BooksGetBooksService>();
}

#endregion
