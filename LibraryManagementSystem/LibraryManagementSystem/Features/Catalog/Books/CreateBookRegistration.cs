using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Catalog.Books;

#region Related declarations

public static class CreateBookRegistration
{
    public static IServiceCollection AddCreateBookFeature(this IServiceCollection services) => services.AddTransient<BooksCreateBookService>();
}

#endregion
