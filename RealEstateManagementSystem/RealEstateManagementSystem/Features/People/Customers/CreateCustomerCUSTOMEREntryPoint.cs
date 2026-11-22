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
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        var result = services.GetRequiredService<CustomersCreateCustomerService>().CreateCustomer(
            new(
            lblpath.Text,
            txtCustomerName.Text,
            txtAddress.Text,
            txtPhoneNo.Text,
            txt_Mobile.Text,
            txtEmail.Text,
            txt_extra1.Text,
            txt_extradetail1.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Reset();

        #endregion
    }
}
