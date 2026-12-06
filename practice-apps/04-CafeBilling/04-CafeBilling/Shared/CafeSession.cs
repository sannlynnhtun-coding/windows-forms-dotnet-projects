namespace CafeBilling.Shared;

public sealed class CafeSession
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

    public bool CanSell => Role is "Owner" or "Barista";

    public bool IsOwner => Role == "Owner";

    internal bool TrySignIn(string username, string password)
    {
        #region Validate the existing practice accounts

        if (username.Equals("owner", StringComparison.OrdinalIgnoreCase) && password == "owner123")
            SignIn("Owner", "Cafe Owner");
        else if (username.Equals("barista", StringComparison.OrdinalIgnoreCase) && password == "cafe123")
            SignIn("Barista", "Lead Barista");
        else
            return false;

        return true;

        #endregion
    }

    public void SignIn(string role, string name)
    {
        #region Save the demo session

        Role = role;

        Name = name;

        #endregion
    }
}
