namespace ElectronicsStock.Shared;

public sealed class TechHubSession
{
    #region Current operator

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

    public bool CanOperate => Role is "Manager" or "Staff";

    public bool IsManager => Role == "Manager";

    public void SignIn(string name, string role) => (Name, Role) = (name, role);

    public void SignOut() => (Name, Role) = ("", "");

    #endregion
}
