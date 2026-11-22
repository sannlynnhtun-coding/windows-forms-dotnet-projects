using Shared;
using System;
using System.IO;
using System.Data.OleDb;


namespace RealEstateManagementSystem.Shared;

#region Related declarations

public sealed class CompanyFiles(string dataDirectory)
{
    public string DataDirectory
    {
        get;
    } = Path.GetFullPath(dataDirectory);

    public string RegistryPath => Path.Combine(DataDirectory, "accountmanagement.mdb");

    public string RegistryConnectionString => RegistryPath.ToCompanyConnectionString();
}

#endregion
