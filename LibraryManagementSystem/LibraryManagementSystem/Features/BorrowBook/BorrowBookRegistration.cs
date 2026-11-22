using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.BorrowBook;

#region Related declarations

public static class BorrowBookRegistration
{
    public static IServiceCollection AddBorrowBookFeature(this IServiceCollection services) => services.AddTransient<BorrowBookService>();
}

#endregion
