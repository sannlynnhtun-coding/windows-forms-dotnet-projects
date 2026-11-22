using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Shared.AcademicLookups;

#region Related declarations

public static class GetAcademicYearsRegistration
{
    public static IServiceCollection AddGetAcademicYearsFeature(this IServiceCollection services) => services

        .AddTransient<AcademicLookupsGetAcademicYearsService>();
}

#endregion
