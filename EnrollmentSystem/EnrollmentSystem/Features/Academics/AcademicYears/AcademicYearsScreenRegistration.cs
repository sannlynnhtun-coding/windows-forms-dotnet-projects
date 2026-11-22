using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Features.Academics.AcademicYears;

#region Related declarations

public static class AcademicYearsScreenRegistration
{
    public static IServiceCollection AddAcademicYearsScreen(this IServiceCollection services) => services.AddTransient<EnrollmentSystem.frmSy>();
}

#endregion
