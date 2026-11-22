using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateGroup;

#region Related declarations

public static class UpdateGroupRegistration
{
    public static IServiceCollection AddUpdateGroupFeature(this IServiceCollection services) => services.AddTransient<UpdateGroupService>();
}

#endregion
