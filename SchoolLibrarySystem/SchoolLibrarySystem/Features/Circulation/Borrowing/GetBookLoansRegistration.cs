using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.Borrowing;

#region Related declarations

public static class GetBookLoansRegistration
{
    public static IServiceCollection AddGetBookLoansFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmBorrow>()
        .AddTransient<BorrowingGetBookLoansService>();
}

#endregion
