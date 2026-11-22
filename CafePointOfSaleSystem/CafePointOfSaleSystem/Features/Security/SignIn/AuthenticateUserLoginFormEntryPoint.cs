using System;
using System.Windows.Forms;

namespace CafePointOfSaleSystem;

public partial class LoginForm
{
    private void btnSignIn_Click(object sender, EventArgs e)
    {
        #region btn Sign In Click

        var result = authenticateUser.AuthenticateUser(new(txtUserName.Text, txtPassword.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        MessageBox.Show("Successfully Logged In");

        var main = new Form1();

        main.lblHello.Text = "User: " + result.Data.Username;

        main.Show();

        #endregion
    }
}
