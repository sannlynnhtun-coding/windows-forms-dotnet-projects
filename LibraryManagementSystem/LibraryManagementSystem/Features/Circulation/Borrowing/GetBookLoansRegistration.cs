using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.Borrowing;

#region Related declarations

public static class GetBookLoansRegistration
{
    public static IServiceCollection AddGetBookLoansFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBorrow>()
        .AddTransient<BorrowingGetBookLoansService>();
}

#endregion
