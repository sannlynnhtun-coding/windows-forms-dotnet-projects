using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.QuickPayments;

#region Related declarations

public static class RecordQuickPaymentRegistration
{
    public static IServiceCollection AddRecordQuickPaymentFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PAYMENT>()
        .AddTransient<QuickPaymentsRecordQuickPaymentService>();
}

#endregion
