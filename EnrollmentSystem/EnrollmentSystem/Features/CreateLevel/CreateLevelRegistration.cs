using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.CreateLevel;

#region Related declarations

public static class CreateLevelRegistration
{
    public static IServiceCollection AddCreateLevelFeature(this IServiceCollection services) => services.AddTransient<CreateLevelService>();
}

#endregion
