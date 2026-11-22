using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBorrowerDetails;

#region Related declarations

public static class GetBorrowerDetailsRegistration
{
    public static IServiceCollection AddGetBorrowerDetailsFeature(this IServiceCollection services) => services.AddTransient<GetBorrowerDetailsService>();
}

#endregion
