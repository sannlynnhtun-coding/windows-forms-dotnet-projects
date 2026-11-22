using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.CalculateStudentAge;

#region Related declarations

public static class CalculateStudentAgeRegistration
{
    public static IServiceCollection AddCalculateStudentAgeFeature(this IServiceCollection services) => services.AddTransient<CalculateStudentAgeService>();
}

#endregion
