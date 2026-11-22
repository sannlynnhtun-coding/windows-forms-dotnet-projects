using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.DeleteBook;

#region Related declarations

public static class DeleteBookRegistration
{
    public static IServiceCollection AddDeleteBookFeature(this IServiceCollection services) => services.AddTransient<DeleteBookService>();
}

#endregion
