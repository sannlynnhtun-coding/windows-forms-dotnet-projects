using System;
using System.Collections.Generic;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.GetMembers;

#region Related declarations

public static class GetMembersRegistration
{
    public static IServiceCollection AddGetMembersFeature(this IServiceCollection services) => services
        .AddTransient<MemberManagementSystem.Main>()
        .AddTransient<GetMembersService>();
}

#endregion
