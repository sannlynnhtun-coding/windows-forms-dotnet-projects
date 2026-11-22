using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetAcademicYears;

#region Related declarations

public static class GetAcademicYearsRegistration
{
    public static IServiceCollection AddGetAcademicYearsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmSy>()
        .AddTransient<GetAcademicYearsService>();
}

#endregion
