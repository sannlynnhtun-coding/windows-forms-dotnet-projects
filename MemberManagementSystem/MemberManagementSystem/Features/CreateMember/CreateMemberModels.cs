using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.CreateMember;

#region Data contracts

public sealed record CreateMemberRequest(string Firstname, string Lastname, string Address, string Age, string Gender);

public sealed record CreateMemberResponse(long Id);

#endregion
