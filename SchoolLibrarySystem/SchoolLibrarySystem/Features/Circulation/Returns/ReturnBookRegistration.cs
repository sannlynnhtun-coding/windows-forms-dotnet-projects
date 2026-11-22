using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.Returns;

#region Related declarations

public static class ReturnBookRegistration
{
    public static IServiceCollection AddReturnBookFeature(this IServiceCollection services) => services.AddTransient<ReturnsReturnBookService>();
}

#endregion
