namespace BusinessPracticeSystem.Shared.Database;

public sealed record PracticeContext(string Root, string Workspace, DateOnly BusinessDate, string BranchId)
{
    #region Practice identity

    public const string Host = "BusinessPracticeSystem";

    public string Scope(int title) => $"title-{title:00}/practice";

    #endregion
}
