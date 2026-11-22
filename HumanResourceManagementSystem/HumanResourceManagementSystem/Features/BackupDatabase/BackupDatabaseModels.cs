using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.BackupDatabase;

#region Data contracts

public sealed record BackupDatabaseRequest(string Folder);

public sealed record BackupDatabaseResponse(string Path);

#endregion
