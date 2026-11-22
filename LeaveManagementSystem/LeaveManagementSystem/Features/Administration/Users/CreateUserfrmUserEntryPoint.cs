using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Administration.Users;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void CreateUser()
    {
        #region Prepare result

        var result = services.GetRequiredService<UsersCreateUserService>().CreateUser(
            new(
            txtId.Text,
            txtname.Text,
            txtusername.Text,
            txtpass.Text,
            txtrpass.Text,
            cboType.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            tstripAdd_Click(this, EventArgs.Empty);

        #endregion
    }
}
