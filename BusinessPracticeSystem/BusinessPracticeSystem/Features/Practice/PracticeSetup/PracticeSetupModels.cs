namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

#region Immutable contracts

public sealed record ShowPracticeSetupRequest;

public sealed record ShowPracticeSetupResponse(string Workspace, string Path, bool Exists, string ConfirmationToken);

public sealed record CreatePracticeWorkspaceRequest(int FixtureVersion = 1);

public sealed record CreatePracticeWorkspaceResponse(string Path, int FixtureVersion);

public sealed record ResetPracticeWorkspaceRequest(string ConfirmationToken, bool Confirmed);

public sealed record ResetPracticeWorkspaceResponse(string Path, string BackupPath);

#endregion
