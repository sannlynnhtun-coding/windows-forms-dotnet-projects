namespace CafeBilling.Features.Login.SignIn;

public sealed class LoginSignInService(CafeSession session)
{
    public Result<SignInResponse> SignIn(SignInRequest request)
    {
        #region Validate the existing café practice account and open its session

        if (!session.TrySignIn(request.Username, request.Password))
            return Result<SignInResponse>.Failure("INVALID_CREDENTIALS", "Invalid username or password.");

        return Result<SignInResponse>.Success(new(session.Role, session.Name));

        #endregion
    }
}
