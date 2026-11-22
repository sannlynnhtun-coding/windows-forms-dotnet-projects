using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.People.Borrowers;

#region Related declarations

public static class GetBorrowersRegistration
{
    public static IServiceCollection AddGetBorrowersFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmBorrower>()
        .AddTransient<BorrowersGetBorrowersService>();
}

#endregion
