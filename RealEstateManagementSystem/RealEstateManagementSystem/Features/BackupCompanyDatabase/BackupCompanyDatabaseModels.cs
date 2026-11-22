using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.BackupCompanyDatabase;

#region Data contracts

public sealed record BackupCompanyDatabaseRequest(
    string ConnectionString,
    string CompanyName,
    System.Collections.Generic.IReadOnlyList<string> Drives);

public sealed record BackupCompanyDatabaseResponse(System.Collections.Generic.IReadOnlyList<string> Files);

#endregion
