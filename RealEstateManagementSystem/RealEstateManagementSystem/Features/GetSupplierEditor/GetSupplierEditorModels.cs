using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetSupplierEditor;

#region Data contracts

public sealed record GetSupplierEditorRequest(string ConnectionString);

public sealed record GetSupplierEditorResponse(string NextId, DataTable Table);

#endregion
