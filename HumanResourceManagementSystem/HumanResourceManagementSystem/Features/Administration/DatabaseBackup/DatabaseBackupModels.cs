using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Administration.DatabaseBackup;

#region BackupDatabase contracts

public sealed record BackupDatabaseRequest(string Folder);

public sealed record BackupDatabaseResponse(string Path);

#endregion
