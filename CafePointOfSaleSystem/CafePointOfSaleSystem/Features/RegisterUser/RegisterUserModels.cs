using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.RegisterUser;

#region Data contracts

public sealed record RegisterUserRequest(string Username, string Password, string Name, string Surname, string Email);

public sealed record RegisterUserResponse(string Username);

#endregion
