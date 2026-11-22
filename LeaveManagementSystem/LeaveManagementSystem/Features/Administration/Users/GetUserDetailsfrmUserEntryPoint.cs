using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Administration.Users;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        string id = Convert.ToString(dtglist.CurrentRow?.Cells[0].Value) ?? "";
        var result = services.GetRequiredService<UsersGetUserDetailsService>().GetUserDetails(new(id));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtId.Text = id;
        txtId.Enabled = false;

        txtname.Text = Convert.ToString(row["name"]);

        txtusername.Text = Convert.ToString(row["username"]);

        cboType.Text = Convert.ToString(row["type"]);

        txtpass.Clear();

        txtrpass.Clear();

        lblTitle.Text = "Update User";

        ShowEditor(true);

        #endregion
    }
}
