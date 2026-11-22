namespace HumanResourceManagementSystem.Features.AuthenticateUser;

#region Data contracts

public sealed record AuthenticateUserRequest(string Username, string Password);

public sealed record AuthenticateUserResponse(string Username, string AccountType);

#endregion
