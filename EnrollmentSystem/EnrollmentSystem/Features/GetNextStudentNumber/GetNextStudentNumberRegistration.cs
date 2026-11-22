using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetNextStudentNumber;

#region Related declarations

public static class GetNextStudentNumberRegistration
{
    public static IServiceCollection AddGetNextStudentNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextStudentNumberService>();
}

#endregion
