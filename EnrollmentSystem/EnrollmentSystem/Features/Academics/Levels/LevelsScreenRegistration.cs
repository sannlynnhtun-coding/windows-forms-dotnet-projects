using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Features.Academics.Levels;

#region Related declarations

public static class LevelsScreenRegistration
{
    public static IServiceCollection AddLevelsScreen(this IServiceCollection services) => services.AddTransient<EnrollmentSystem.frmLevel>();
}

#endregion
