using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Catalog.Books;

#region Related declarations

public static class UpdateBookRegistration
{
    public static IServiceCollection AddUpdateBookFeature(this IServiceCollection services) => services.AddTransient<BooksUpdateBookService>();
}

#endregion
