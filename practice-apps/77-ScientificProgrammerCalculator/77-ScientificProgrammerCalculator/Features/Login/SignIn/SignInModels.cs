namespace ScientificProgrammerCalculator.Features.Login.SignIn;

#region Sign-in contracts

public sealed record SignInRequest(string Username, string Password)
{
    public override string ToString() => nameof(SignInRequest);
}

public sealed record SignInResponse(string Role, string FullName);

#endregion
