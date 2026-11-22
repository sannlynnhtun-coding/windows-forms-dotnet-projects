using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBookLoans;

#region Related declarations

public static class GetBookLoansRegistration
{
    public static IServiceCollection AddGetBookLoansFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmBorrow>()
        .AddTransient<GetBookLoansService>();
}

#endregion
