using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.Returns;

#region Related declarations

public static class GetLoanDetailsRegistration
{
    public static IServiceCollection AddGetLoanDetailsFeature(this IServiceCollection services) => services.AddTransient<ReturnsGetLoanDetailsService>();
}

#endregion
