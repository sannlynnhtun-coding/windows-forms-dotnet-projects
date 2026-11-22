using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.Borrowing;

#region Related declarations

public static class BorrowBookRegistration
{
    public static IServiceCollection AddBorrowBookFeature(this IServiceCollection services) => services.AddTransient<BorrowingBorrowBookService>();
}

#endregion
