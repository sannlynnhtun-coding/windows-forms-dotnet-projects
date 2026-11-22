using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBorrowerDetails;

#region Related declarations

public static class GetBorrowerDetailsRegistration
{
    public static IServiceCollection AddGetBorrowerDetailsFeature(this IServiceCollection services) => services.AddTransient<GetBorrowerDetailsService>();
}

#endregion
