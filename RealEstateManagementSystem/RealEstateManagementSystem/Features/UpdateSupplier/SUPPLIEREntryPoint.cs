using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.UpdateSupplier;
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
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        var result = services.GetRequiredService<UpdateSupplierService>().Execute(
            new(
            lblpath.Text,
            txtSupplierid.Text,
            txtSupplierName.Text,
            txtAddress.Text,
            txtPhoneNo.Text,
            txtEmail.Text,
            txt_extra1.Text,
            txt_extradetail1.Text,
            txtOpbal.Text,
            cmbcrdr.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
