using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Administration.Companies;

namespace RealEstateManagementSystem;

public partial class COMPANY
{
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        int.TryParse(lblcompanyid.Text, out int id);

        var result = services.GetRequiredService<CompaniesUpdateCompanyService>().UpdateCompany(
            new(
            id,
            txtCompanyName.Text,
            txtAddress.Text,
            txtPhoneNo.Text,
            txtEmail.Text,
            txtWeb.Text,
            dtpfromDate.Value,
            dtpclosingdate.Value,
            txtTinNo.Text,
            txtCstNo.Text,
            txt_extra1.Text,
            txt_extra2.Text));

        MessageBox.Show(result.Message);

        #endregion
    }
}
