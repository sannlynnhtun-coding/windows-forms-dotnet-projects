using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteServiceCall;

#region Data contracts

public sealed record DeleteServiceCallRequest(string ConnectionString, int Id);

public sealed record DeleteServiceCallResponse();

#endregion
