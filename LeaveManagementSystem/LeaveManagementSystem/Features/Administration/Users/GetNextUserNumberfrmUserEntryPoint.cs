using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Administration.Users;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void tstripAdd_Click(object sender, EventArgs e)
    {
        #region tstrip Add Click

        GroupBox1.ClearInputFields();

        lblTitle.Text = "Add New User";

        txtId.Enabled = false;

        var result = services.GetRequiredService<UsersGetNextUserNumberService>().GetNextUserNumber(new());

        txtId.Text = result.IsSuccess ? result.Data.Id : "";

        if (result.IsError)
            MessageBox.Show(result.Message);

        ShowEditor(true);

        #endregion
    }
}
