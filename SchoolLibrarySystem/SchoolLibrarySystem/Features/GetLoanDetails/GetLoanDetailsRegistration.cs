using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetLoanDetails;

#region Related declarations

public static class GetLoanDetailsRegistration
{
    public static IServiceCollection AddGetLoanDetailsFeature(this IServiceCollection services) => services.AddTransient<GetLoanDetailsService>();
}

#endregion
