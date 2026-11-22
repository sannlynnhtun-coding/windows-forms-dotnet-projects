namespace BusinessPracticeSystem.Shared.PracticeData;

#region Data contracts

public sealed record PracticeWorkspace(string Name, string Path, int FixtureVersion, int ProductCount);

#endregion
