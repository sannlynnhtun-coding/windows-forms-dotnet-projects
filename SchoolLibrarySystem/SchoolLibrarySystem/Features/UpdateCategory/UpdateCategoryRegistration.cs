using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.UpdateCategory;

#region Related declarations

public static class UpdateCategoryRegistration
{
    public static IServiceCollection AddUpdateCategoryFeature(this IServiceCollection services) => services.AddTransient<UpdateCategoryService>();
}

#endregion
