using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Sections;

#region Related declarations

public static class CreateSectionRegistration
{
    public static IServiceCollection AddCreateSectionFeature(this IServiceCollection services) => services.AddTransient<SectionsCreateSectionService>();
}

#endregion
