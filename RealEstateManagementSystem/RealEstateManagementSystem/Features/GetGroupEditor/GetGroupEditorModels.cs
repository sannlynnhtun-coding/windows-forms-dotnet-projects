using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetGroupEditor;

#region Data contracts

public sealed record GetGroupEditorRequest(string ConnectionString);

public sealed record GetGroupEditorResponse(string NextId, DataTable Table);

#endregion
