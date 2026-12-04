namespace RestaurantPos.Shared;

public sealed class PosSession
{
    public string Role
    {
        get;
        private set;
    } = "";

    public string Name
    {
        get;
        private set;
    } = "";

    public bool IsManager => Role == "Manager";

    public bool IsSignedIn => Role is "Waiter" or "Manager";

    public void SignIn(string role, string name)
    {
        #region Establish the existing local demo session

        Role = role;

        Name = name;

        #endregion
    }
}
