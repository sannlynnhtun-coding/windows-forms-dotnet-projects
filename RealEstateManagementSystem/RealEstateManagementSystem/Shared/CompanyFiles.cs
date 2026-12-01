using Shared;
using System;
using System.IO;


namespace RealEstateManagementSystem.Shared;

#region Related declarations

public sealed class CompanyFiles(string dataDirectory)
{
    public string DataDirectory
    {
        get;
    } = Path.GetFullPath(dataDirectory);

    public string RegistryPath => Path.Combine(DataDirectory, "accountmanagement.db");

    public string RegistryConnectionString => RegistryPath.ToCompanyConnectionString();
}

#endregion
