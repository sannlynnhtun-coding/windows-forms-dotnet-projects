using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Catalog.Books;

#region Related declarations

public static class DeleteBookRegistration
{
    public static IServiceCollection AddDeleteBookFeature(this IServiceCollection services) => services.AddTransient<BooksDeleteBookService>();
}

#endregion
