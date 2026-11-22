using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.DeleteMember;

#region Data contracts

public sealed record DeleteMemberRequest(long Id);

public sealed record DeleteMemberResponse(long Id);

#endregion
