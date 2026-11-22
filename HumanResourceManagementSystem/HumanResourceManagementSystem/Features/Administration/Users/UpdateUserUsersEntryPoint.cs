using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Administration.Users;

namespace HumanResourceManagementSystem;

public partial class Users
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<UsersUpdateUserService>().UpdateUser(
            new(
            txtuid.Text,
            txtusername.Text,
            txtpassword.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
