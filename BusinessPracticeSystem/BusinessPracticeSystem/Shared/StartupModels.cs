namespace BusinessPracticeSystem.Shared;

public sealed record StartupChoice(bool Create, string Workspace, int? Title, int FixtureVersion);
