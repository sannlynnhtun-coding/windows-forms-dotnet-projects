using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.UpdateMember;

#region Related declarations

public static class UpdateMemberRegistration
{
    public static IServiceCollection AddUpdateMemberFeature(this IServiceCollection services) => services.AddTransient<UpdateMemberService>();
}

#endregion
