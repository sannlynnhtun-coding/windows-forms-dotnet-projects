using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.Returns;

#region Related declarations

public static class GetReturnableLoansRegistration
{
    public static IServiceCollection AddGetReturnableLoansFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmReturned>()
        .AddTransient<ReturnsGetReturnableLoansService>();
}

#endregion
