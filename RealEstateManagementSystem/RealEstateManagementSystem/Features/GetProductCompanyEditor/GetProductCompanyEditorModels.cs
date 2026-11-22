using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetProductCompanyEditor;

#region Data contracts

public sealed record GetProductCompanyEditorRequest(string ConnectionString);

public sealed record GetProductCompanyEditorResponse(string NextId, DataTable Table);

#endregion
