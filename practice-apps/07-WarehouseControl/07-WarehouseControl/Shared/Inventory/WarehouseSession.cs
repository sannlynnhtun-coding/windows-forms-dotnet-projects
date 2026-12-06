namespace WarehouseControl.Shared.Inventory;

public sealed class WarehouseSession
{
    #region Signed-in practice operator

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

    public bool IsManager => Role == "Manager";

    public bool CanOperate => Role is "Manager" or "Storekeeper";

    public void SignIn(string name, string role) => (Name, Role) = (name, role);

    public void SignOut() => (Name, Role) = ("", "");

    #endregion
}
