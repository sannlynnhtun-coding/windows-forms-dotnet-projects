using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Administration.Users;

namespace HumanResourceManagementSystem;

public partial class Users
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<UsersCreateUserService>().CreateUser(
            new(
            txtuid.Text,
            txtempid.Text,
            txtusername.Text,
            txtpassword.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
