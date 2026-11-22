using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.CreateBook;

#region Related declarations

public static class CreateBookRegistration
{
    public static IServiceCollection AddCreateBookFeature(this IServiceCollection services) => services.AddTransient<CreateBookService>();
}

#endregion
