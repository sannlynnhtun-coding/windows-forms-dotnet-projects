using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Sections;

#region Related declarations

public static class UpdateSectionRegistration
{
    public static IServiceCollection AddUpdateSectionFeature(this IServiceCollection services) => services.AddTransient<SectionsUpdateSectionService>();
}

#endregion
