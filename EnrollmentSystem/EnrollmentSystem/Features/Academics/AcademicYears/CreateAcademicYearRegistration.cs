using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.AcademicYears;

#region Related declarations

public static class CreateAcademicYearRegistration
{
    public static IServiceCollection AddCreateAcademicYearFeature(this IServiceCollection services) => services.AddTransient<AcademicYearsCreateAcademicYearService>();
}

#endregion
