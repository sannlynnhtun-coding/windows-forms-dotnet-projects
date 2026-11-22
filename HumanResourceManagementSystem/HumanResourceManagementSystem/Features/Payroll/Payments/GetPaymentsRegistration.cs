using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class GetPaymentsRegistration
{
    public static IServiceCollection AddGetPaymentsFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Payment_Details>()
        .AddTransient<PaymentsGetPaymentsService>();
}

#endregion
