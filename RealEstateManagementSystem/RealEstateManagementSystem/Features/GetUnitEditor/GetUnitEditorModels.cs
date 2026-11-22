using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetUnitEditor;

#region Data contracts

public sealed record GetUnitEditorRequest(string ConnectionString);

public sealed record GetUnitEditorResponse(string NextId, DataTable Table);

#endregion
