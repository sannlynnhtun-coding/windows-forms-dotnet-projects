using System;
using System.Collections.Generic;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.Membership.Members;

#region Related declarations

public static class GetMembersRegistration
{
    public static IServiceCollection AddGetMembersFeature(this IServiceCollection services) => services
        .AddTransient<MemberManagementSystem.Main>()
        .AddTransient<MembersGetMembersService>();
}

#endregion
