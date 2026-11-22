using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.AcademicYears;

#region Related declarations

public static class DeleteAcademicYearRegistration
{
    public static IServiceCollection AddDeleteAcademicYearFeature(this IServiceCollection services) => services.AddTransient<AcademicYearsDeleteAcademicYearService>();
}

#endregion
