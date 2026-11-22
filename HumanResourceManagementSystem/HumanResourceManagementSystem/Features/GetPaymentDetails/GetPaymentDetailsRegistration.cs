using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetPaymentDetails;

#region Related declarations

public static class GetPaymentDetailsRegistration
{
    public static IServiceCollection AddGetPaymentDetailsFeature(this IServiceCollection services) => services.AddTransient<GetPaymentDetailsService>();
}

#endregion
