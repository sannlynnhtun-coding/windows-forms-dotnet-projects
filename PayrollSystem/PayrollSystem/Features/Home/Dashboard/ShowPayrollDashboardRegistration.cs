using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Home.Dashboard;

#region Related declarations

public static class ShowPayrollDashboardRegistration
{
    public static IServiceCollection AddShowPayrollDashboardFeature(this IServiceCollection services) => services.AddTransient<PayrollSystem.Form1>();
}

#endregion
