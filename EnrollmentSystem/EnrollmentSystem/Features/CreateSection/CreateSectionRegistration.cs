using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.CreateSection;

#region Related declarations

public static class CreateSectionRegistration
{
    public static IServiceCollection AddCreateSectionFeature(this IServiceCollection services) => services.AddTransient<CreateSectionService>();
}

#endregion
