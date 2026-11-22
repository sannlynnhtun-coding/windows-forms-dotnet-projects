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
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        var result = services.GetRequiredService<CompaniesCreateCompanyService>().CreateCompany(
            new(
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

        if (result.IsSuccess)
        {
            services.GetRequiredService<SELECTCOMPANY>().Show();

            Close();
        }

        #endregion
    }
}
