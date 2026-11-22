using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetPayments;

#region Related declarations

public static class GetPaymentsRegistration
{
    public static IServiceCollection AddGetPaymentsFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Payment_Details>()
        .AddTransient<GetPaymentsService>();
}

#endregion
