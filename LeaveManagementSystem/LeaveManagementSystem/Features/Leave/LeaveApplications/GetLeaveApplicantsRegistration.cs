using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

#region Related declarations

public static class GetLeaveApplicantsRegistration
{
    public static IServiceCollection AddGetLeaveApplicantsFeature(this IServiceCollection services) => services.AddTransient<LeaveApplicationsGetLeaveApplicantsService>();
}

#endregion
