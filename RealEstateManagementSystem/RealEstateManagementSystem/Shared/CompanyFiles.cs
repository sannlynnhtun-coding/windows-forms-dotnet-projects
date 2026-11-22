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

    public string RegistryConnectionString => ConnectionString(RegistryPath);

    public static string ConnectionString(string path) => new OleDbConnectionStringBuilder
    {
        Provider = "Microsoft.Jet.OLEDB.4.0",
        DataSource = path
    }.ConnectionString + ";OLE DB Services=-2";

    public static bool ValidName(string name) => !name.IsNullOrEmpty() && name == name.Trim() && name != "."
        && name != ".."
        && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
}

#endregion
