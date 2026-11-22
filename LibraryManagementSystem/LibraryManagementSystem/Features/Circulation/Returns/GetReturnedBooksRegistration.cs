using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.Returns;

#region Related declarations

public static class GetReturnedBooksRegistration
{
    public static IServiceCollection AddGetReturnedBooksFeature(this IServiceCollection services) => services.AddTransient<ReturnsGetReturnedBooksService>();
}

#endregion
