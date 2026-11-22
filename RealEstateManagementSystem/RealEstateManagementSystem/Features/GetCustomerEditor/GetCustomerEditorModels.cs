using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetCustomerEditor;

#region Data contracts

public sealed record GetCustomerEditorRequest(string ConnectionString);

public sealed record GetCustomerEditorResponse(string NextId, DataTable Table);

#endregion
