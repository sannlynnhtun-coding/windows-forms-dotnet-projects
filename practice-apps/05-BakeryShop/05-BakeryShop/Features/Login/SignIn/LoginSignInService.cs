namespace BakeryShop.Features.Login.SignIn;

public sealed class LoginSignInService(BakerySession session)
{
    public Result<SignInResponse> SignIn(SignInRequest request)
    {
        #region Validate the existing practice accounts and open the session

        var username = request.Username.Trim();
        SignInResponse account;

        if (username.Equals("owner", StringComparison.OrdinalIgnoreCase) && request.Password == "owner123")
            account = new("Owner", "Bakery Owner");
        else if (username.Equals("baker", StringComparison.OrdinalIgnoreCase) && request.Password == "bakery123")
            account = new("Baker", "Head Baker");
        else
            return Result<SignInResponse>.Failure("INVALID_CREDENTIALS", "Invalid username or password.");

        session.SignIn(account.Role, account.Name);

        return Result<SignInResponse>.Success(account);

        #endregion
    }
}
