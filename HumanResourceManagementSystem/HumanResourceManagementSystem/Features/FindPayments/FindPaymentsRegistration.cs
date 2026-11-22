using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.FindPayments;

#region Related declarations

public static class FindPaymentsRegistration
{
    public static IServiceCollection AddFindPaymentsFeature(this IServiceCollection services) => services.AddTransient<FindPaymentsService>();
}

#endregion
