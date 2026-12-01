using System;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using MemberManagementSystem.Shared.DatabaseSetup;
using MemberManagementSystem.Features.Membership.Members;

namespace MemberManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton(
            new MemberDatabase(
            Path.Combine(AppContext.BaseDirectory, "Database", "db_mem.db"),
            Environment.GetEnvironmentVariable("MEMBER_MANAGEMENT_TURSO_URL"),
            Environment.GetEnvironmentVariable("MEMBER_MANAGEMENT_TURSO_AUTH_TOKEN")));

        services.AddInitializeMemberDatabaseFeature();

        services.AddGetMembersFeature();

        services.AddCreateMemberFeature();

        services.AddUpdateMemberFeature();

        services.AddDeleteMemberFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
