using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Catalog.Books;

#region Related declarations

public static class DeleteBookRegistration
{
    public static IServiceCollection AddDeleteBookFeature(this IServiceCollection services) => services.AddTransient<BooksDeleteBookService>();
}

#endregion
