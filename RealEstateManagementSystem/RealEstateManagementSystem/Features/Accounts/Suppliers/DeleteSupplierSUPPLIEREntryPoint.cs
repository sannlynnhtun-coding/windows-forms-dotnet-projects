using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.Suppliers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class SUPPLIER
{
    private void btn_delete_Click(object sender, EventArgs e)
    {
        #region btn delete Click

        var result = services.GetRequiredService<SuppliersDeleteSupplierService>().DeleteSupplier(
            new(
            lblpath.Text,
            txtSupplierid.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
