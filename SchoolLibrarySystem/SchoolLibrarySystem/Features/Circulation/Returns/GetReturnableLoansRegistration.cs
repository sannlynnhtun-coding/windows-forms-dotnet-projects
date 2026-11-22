using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.Returns;

#region Related declarations

public static class GetReturnableLoansRegistration
{
    public static IServiceCollection AddGetReturnableLoansFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmReturned>()
        .AddTransient<ReturnsGetReturnableLoansService>();
}

#endregion
