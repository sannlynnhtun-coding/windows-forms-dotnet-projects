namespace FitnessTrackingApp;

#region Data contracts

internal sealed record LoginRequest(string Username, string Password);

internal sealed record LoginResponse(User User);

#endregion
