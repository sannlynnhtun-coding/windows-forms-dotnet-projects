using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Catalog.Books;

#region Related declarations

public static class GetBooksRegistration
{
    public static IServiceCollection AddGetBooksFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBooks>()
        .AddTransient<BooksGetBooksService>();
}

#endregion
