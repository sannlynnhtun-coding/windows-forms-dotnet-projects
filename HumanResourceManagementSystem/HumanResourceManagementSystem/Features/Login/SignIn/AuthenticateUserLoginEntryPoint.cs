using System;
using System.Windows.Forms;

namespace HumanResourceManagementSystem;

public partial class Login
{
    private void btnlogin_Click(object sender, EventArgs e)
    {
        #region btnlogin Click

        var result = authenticateUser.AuthenticateUser(new(txtuname.Text, txtpwrd.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        Visible = false;

        using var main = new MainMenu();

        main.ShowDialog();

        #endregion
    }
}
