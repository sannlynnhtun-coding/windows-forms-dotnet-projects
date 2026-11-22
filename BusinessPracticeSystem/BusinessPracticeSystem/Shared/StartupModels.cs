namespace BusinessPracticeSystem.Shared;

#region Immutable contracts

public sealed record StartupChoice(bool Create, string Workspace, int? Title, int FixtureVersion);

#endregion
