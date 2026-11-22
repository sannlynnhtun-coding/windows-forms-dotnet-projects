using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetLoanOverdueDuration;

#region Related declarations

public static class GetLoanOverdueDurationRegistration
{
    public static IServiceCollection AddGetLoanOverdueDurationFeature(this IServiceCollection services) => services.AddTransient<GetLoanOverdueDurationService>();
}

#endregion
