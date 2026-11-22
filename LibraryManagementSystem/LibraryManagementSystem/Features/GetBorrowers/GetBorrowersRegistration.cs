using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBorrowers;

#region Related declarations

public static class GetBorrowersRegistration
{
    public static IServiceCollection AddGetBorrowersFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBorrower>()
        .AddTransient<GetBorrowersService>();
}

#endregion
