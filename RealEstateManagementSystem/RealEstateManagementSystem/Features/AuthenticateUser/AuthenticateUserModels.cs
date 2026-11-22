namespace RealEstateManagementSystem.Features.AuthenticateUser;

#region Data contracts

public sealed record AuthenticateUserRequest(string Username, string Password, string CompanyConnectionString = null);

public sealed record AuthenticateUserResponse(string Username, string AccountType);

#endregion
