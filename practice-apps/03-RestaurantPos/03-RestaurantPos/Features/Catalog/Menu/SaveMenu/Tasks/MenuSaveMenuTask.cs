namespace RestaurantPos.Features.Catalog.Menu;

public sealed class MenuSaveMenuTask
{
    public Result<bool> Validate(SaveMenuRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (!session.IsManager)
            return Result<bool>.Failure("MANAGER_REQUIRED", "Manager access is required.");

        if (request.Id < 0 || request.Name.IsNullOrEmpty() || request.Name.Length > 100
            || request.Category.IsNullOrEmpty()
            || request.Category.Length > 100
            || request.PriceMinor is < 1 or > 100000000)
            return Result<bool>.Failure(
                "INVALID_MENU",
                "Name/category must be 1-100 characters; price 0.01-1,000,000.00.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<MenuSaveState> Check(IDbConnection connection, IDbTransaction transaction, SaveMenuRequest request)
    {
        #region Check current business state

        if (request.Id > 0
            && connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM RestaurantMenu WHERE Id=@Id",
            request,
            transaction) == 0)
            return Result<MenuSaveState>.Failure("NOT_FOUND", "Menu item was not found.");

        return Result<MenuSaveState>.Success(new(request.Id, ""));

        #endregion
    }

    public Result<MenuSaveReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        SaveMenuRequest request,
        MenuSaveState state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        var values = new
        {
            request.Id,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            request.PriceMinor,
            Available = request.Available ? 1 : 0
        };

        if (request.Id == 0)
            connection.Execute(
                "INSERT INTO RestaurantMenu(Name,Category,PriceMinor,Available) VALUES(@Name,@Category,@PriceMinor,@Available)",
                values,
                transaction);
        else
            connection.Execute(
                "UPDATE RestaurantMenu SET Name=@Name,Category=@Category,PriceMinor=@PriceMinor,Available=@Available WHERE Id=@Id",
                values,
                transaction);

        var id = request.Id == 0 ? connection.ExecuteScalar<long>(
            "SELECT last_insert_rowid()",
            transaction: transaction) : request.Id;

        return Result<MenuSaveReply>.Success(new(id, "Menu saved."));

        #endregion
    }
}
