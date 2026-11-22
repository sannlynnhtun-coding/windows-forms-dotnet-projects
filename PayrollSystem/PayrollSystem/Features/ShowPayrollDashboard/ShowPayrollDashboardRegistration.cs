using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.ShowPayrollDashboard;

#region Related declarations

public static class ShowPayrollDashboardRegistration
{
    public static IServiceCollection AddShowPayrollDashboardFeature(this IServiceCollection services) => services.AddTransient<PayrollSystem.Form1>();
}

#endregion
