using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CalculatePlotSale;

#region Data contracts

public sealed record CalculatePlotSaleRequest(string Size, string Rate, string Booking, string Agreement);

public sealed record CalculatePlotSaleResponse(int Total, int Paid, int Balance);

#endregion
