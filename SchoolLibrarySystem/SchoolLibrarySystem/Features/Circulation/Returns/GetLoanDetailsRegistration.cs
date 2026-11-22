using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.Returns;

#region Related declarations

public static class GetLoanDetailsRegistration
{
    public static IServiceCollection AddGetLoanDetailsFeature(this IServiceCollection services) => services.AddTransient<ReturnsGetLoanDetailsService>();
}

#endregion
