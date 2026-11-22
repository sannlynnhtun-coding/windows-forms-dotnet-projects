using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.People.Customers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem;

public partial class CUSTOMER
{
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        var result = services.GetRequiredService<CustomersUpdateCustomerService>().UpdateCustomer(
            new(
            lblpath.Text,
            txtCustomerName.Text,
            txtAddress.Text,
            txtPhoneNo.Text,
            txt_Mobile.Text,
            txtEmail.Text,
            txt_extra1.Text,
            txt_extradetail1.Text,
            txtcustid.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
