using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetReturnedBooks;

#region Related declarations

public static class GetReturnedBooksRegistration
{
    public static IServiceCollection AddGetReturnedBooksFeature(this IServiceCollection services) => services.AddTransient<GetReturnedBooksService>();
}

#endregion
