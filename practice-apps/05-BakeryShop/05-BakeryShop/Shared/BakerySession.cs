namespace BakeryShop.Shared;

public sealed class BakerySession
{
    public string Name
    {
        get;
        private set;
    } = "";

    public string Role
    {
        get;
        private set;
    } = "";

    public bool IsOwner => Role == "Owner";

    public bool CanOperate => Role is "Owner" or "Baker";

    public bool TrySignIn(string username, string password)
    {
        #region Validate the existing practice accounts

        if (username.Equals("owner", StringComparison.OrdinalIgnoreCase) && password == "owner123")
            (Role, Name) = ("Owner", "Bakery Owner");
        else if (username.Equals("baker", StringComparison.OrdinalIgnoreCase) && password == "bakery123")
            (Role, Name) = ("Baker", "Head Baker");
        else
            return false;

        return true;

        #endregion
    }

    internal void SignOut() => (Role, Name) = ("", "");
}
