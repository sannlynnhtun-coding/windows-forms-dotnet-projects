using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.SettleOverdueLoan;

#region Related declarations

public static class SettleOverdueLoanRegistration
{
    public static IServiceCollection AddSettleOverdueLoanFeature(this IServiceCollection services) => services.AddTransient<SettleOverdueLoanService>();
}

#endregion
