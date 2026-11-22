using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Shared.DatabaseSetup;

#region Related declarations

public static class InitializeMemberDatabaseRegistration
{
    public static IServiceCollection AddInitializeMemberDatabaseFeature(this IServiceCollection services) => services.AddTransient<DatabaseSetupInitializeMemberDatabaseService>();
}

#endregion
