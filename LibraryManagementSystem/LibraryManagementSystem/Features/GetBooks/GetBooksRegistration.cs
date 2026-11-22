using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBooks;

#region Related declarations

public static class GetBooksRegistration
{
    public static IServiceCollection AddGetBooksFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBooks>()
        .AddTransient<GetBooksService>();
}

#endregion
