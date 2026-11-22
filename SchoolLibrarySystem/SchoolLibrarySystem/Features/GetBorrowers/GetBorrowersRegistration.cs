using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBorrowers;

#region Related declarations

public static class GetBorrowersRegistration
{
    public static IServiceCollection AddGetBorrowersFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmBorrower>()
        .AddTransient<GetBorrowersService>();
}

#endregion
