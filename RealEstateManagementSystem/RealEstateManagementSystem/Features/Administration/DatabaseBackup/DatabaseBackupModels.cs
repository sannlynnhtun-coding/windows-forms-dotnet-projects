using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Administration.DatabaseBackup;

#region BackupCompanyDatabase contracts

public sealed record BackupCompanyDatabaseRequest(
    string ConnectionString,
    string CompanyName,
    System.Collections.Generic.IReadOnlyList<string> Drives);

public sealed record BackupCompanyDatabaseResponse(System.Collections.Generic.IReadOnlyList<string> Files);

#endregion
