using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetReturnableLoans;

#region Related declarations

public static class GetReturnableLoansRegistration
{
    public static IServiceCollection AddGetReturnableLoansFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmReturned>()
        .AddTransient<GetReturnableLoansService>();
}

#endregion
