namespace BakeryShop.Shared;

#region Related declarations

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

    internal void SignIn(string role, string name) => (Role, Name) = (role, name);

    internal void SignOut() => (Role, Name) = ("", "");
}

#endregion
