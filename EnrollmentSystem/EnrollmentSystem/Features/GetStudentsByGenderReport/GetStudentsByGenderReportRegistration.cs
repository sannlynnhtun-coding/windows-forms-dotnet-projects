using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetStudentsByGenderReport;

#region Related declarations

public static class GetStudentsByGenderReportRegistration
{
    public static IServiceCollection AddGetStudentsByGenderReportFeature(this IServiceCollection services) => services.AddTransient<GetStudentsByGenderReportService>();
}

#endregion
