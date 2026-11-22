using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.CreateTax;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class TAX
{
    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        var result = services.GetRequiredService<CreateTaxService>().Execute(
            new(
            lblpath.Text,
            lbltaxid.Text,
            txtTaxName.Text,
            cmbTaxType.Text,
            txttaxper.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
