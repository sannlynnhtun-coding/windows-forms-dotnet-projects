using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.UpdateCategory;

#region Related declarations

public static class UpdateCategoryRegistration
{
    public static IServiceCollection AddUpdateCategoryFeature(this IServiceCollection services) => services.AddTransient<UpdateCategoryService>();
}

#endregion
