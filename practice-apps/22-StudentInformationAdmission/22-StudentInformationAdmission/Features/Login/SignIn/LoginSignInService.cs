using StudentInformationAdmission.Shared.Database;

namespace StudentInformationAdmission.Features.Login.SignIn;

public sealed class LoginSignInService(StudentInformationAdmissionDatabase database)
{
    public Result<SignInResponse> SignIn(SignInRequest request)
    {
        #region Verify the existing practice account

        var account = database.Authenticate(request.Username, request.Password);

        if (!account.Success)
            return Result<SignInResponse>.Failure("INVALID_CREDENTIALS", "Invalid username or password.");

        return Result<SignInResponse>.Success(new(account.Role, account.FullName));

        #endregion
    }
}
