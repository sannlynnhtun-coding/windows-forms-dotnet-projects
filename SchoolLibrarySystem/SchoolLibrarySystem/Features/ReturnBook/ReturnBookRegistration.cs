using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.ReturnBook;

#region Related declarations

public static class ReturnBookRegistration
{
    public static IServiceCollection AddReturnBookFeature(this IServiceCollection services) => services.AddTransient<ReturnBookService>();
}

#endregion
