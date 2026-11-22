using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetEstateCustomers;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void LoadCustomers()
    {
        #region Load Customers

        var result = services.GetRequiredService<GetEstateCustomersService>().Execute(new(lblpath.Text));

        if (result.IsSuccess)
            FormUi.Choices(cmbCustomer, result.Data.Table, "CUSTOMERNAME");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
