using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.UpdateSection;

#region Related declarations

public static class UpdateSectionRegistration
{
    public static IServiceCollection AddUpdateSectionFeature(this IServiceCollection services) => services.AddTransient<UpdateSectionService>();
}

#endregion
