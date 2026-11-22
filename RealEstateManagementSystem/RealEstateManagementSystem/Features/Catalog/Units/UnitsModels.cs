using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Catalog.Units;

#region CreateUnit contracts

public sealed record CreateUnitRequest(string ConnectionString, string UNITID, string UNITNAME);

public sealed record CreateUnitResponse();

#endregion

#region DeleteUnit contracts

public sealed record DeleteUnitRequest(string ConnectionString, string UNITID);

public sealed record DeleteUnitResponse();

#endregion

#region GetUnitEditor contracts

public sealed record GetUnitEditorRequest(string ConnectionString);

public sealed record GetUnitEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateUnit contracts

public sealed record UpdateUnitRequest(string ConnectionString, string UNITID, string UNITNAME);

public sealed record UpdateUnitResponse();

#endregion
