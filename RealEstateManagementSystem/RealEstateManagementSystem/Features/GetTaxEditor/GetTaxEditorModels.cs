using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetTaxEditor;

#region Data contracts

public sealed record GetTaxEditorRequest(string ConnectionString);

public sealed record GetTaxEditorResponse(string NextId, DataTable Table);

#endregion
