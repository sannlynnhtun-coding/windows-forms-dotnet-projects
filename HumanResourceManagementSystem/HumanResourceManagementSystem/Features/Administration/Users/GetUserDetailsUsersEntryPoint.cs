using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Administration.Users;

namespace HumanResourceManagementSystem;

public partial class Users
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<UsersGetUserDetailsService>().GetUserDetails(new(txtfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtuid.Text = Convert.ToString(row["Login_id"]);

        txtempid.Text = Convert.ToString(row["Emp_Id"]);

        txtusername.Text = Convert.ToString(row["Username"]);

        #endregion
    }
}
