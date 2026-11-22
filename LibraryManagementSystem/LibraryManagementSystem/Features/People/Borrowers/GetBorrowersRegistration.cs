using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.People.Borrowers;

#region Related declarations

public static class GetBorrowersRegistration
{
    public static IServiceCollection AddGetBorrowersFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBorrower>()
        .AddTransient<BorrowersGetBorrowersService>();
}

#endregion
