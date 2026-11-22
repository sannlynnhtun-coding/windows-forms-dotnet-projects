using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetReturnableLoans;

#region Related declarations

public static class GetReturnableLoansRegistration
{
    public static IServiceCollection AddGetReturnableLoansFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmReturned>()
        .AddTransient<GetReturnableLoansService>();
}

#endregion
