using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class FindPaymentsRegistration
{
    public static IServiceCollection AddFindPaymentsFeature(this IServiceCollection services) => services.AddTransient<PaymentsFindPaymentsService>();
}

#endregion
