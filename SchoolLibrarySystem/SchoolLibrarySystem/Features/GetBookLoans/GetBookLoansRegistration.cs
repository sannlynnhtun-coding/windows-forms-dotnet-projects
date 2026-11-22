using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBookLoans;

#region Related declarations

public static class GetBookLoansRegistration
{
    public static IServiceCollection AddGetBookLoansFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmBorrow>()
        .AddTransient<GetBookLoansService>();
}

#endregion
