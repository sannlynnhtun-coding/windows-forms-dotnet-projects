using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetCustomerAccountEditor;

#region Data contracts

public sealed record GetCustomerAccountEditorRequest(string ConnectionString);

public sealed record GetCustomerAccountEditorResponse(string NextId, DataTable Table);

#endregion
