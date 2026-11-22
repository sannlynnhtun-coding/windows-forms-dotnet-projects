using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.UpdateBook;

#region Related declarations

public static class UpdateBookRegistration
{
    public static IServiceCollection AddUpdateBookFeature(this IServiceCollection services) => services.AddTransient<UpdateBookService>();
}

#endregion
