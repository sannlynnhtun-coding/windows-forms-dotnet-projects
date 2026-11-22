using System;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using MemberManagementSystem.Features.InitializeMemberDatabase;
using MemberManagementSystem.Features.GetMembers;
using MemberManagementSystem.Features.CreateMember;
using MemberManagementSystem.Features.UpdateMember;
using MemberManagementSystem.Features.DeleteMember;

namespace MemberManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

        services.AddSingleton(new MemberDatabase(Path.Combine(AppContext.BaseDirectory, "Database", "db_mem.db")));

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
