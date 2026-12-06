namespace FitnessTrackingApp;

#region Data contracts

internal sealed record RegisterRequest(string Username, string Password);

internal sealed record RegisterResponse(string Username);

#endregion
