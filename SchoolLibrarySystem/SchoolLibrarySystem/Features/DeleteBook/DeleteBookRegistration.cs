using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.DeleteBook;

#region Related declarations

public static class DeleteBookRegistration
{
    public static IServiceCollection AddDeleteBookFeature(this IServiceCollection services) => services.AddTransient<DeleteBookService>();
}

#endregion
