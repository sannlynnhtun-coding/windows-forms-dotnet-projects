using System;
using System.Windows.Forms;

namespace BakeryInventorySystem;

public partial class frmLogin
{
    private void OK_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = authenticateUser.AuthenticateUser(new(UsernameTextBox.Text, PasswordTextBox.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Show

        MessageBox.Show("User successfully logged in");

        frm.enable_menu();

        Close();

        #endregion
    }
}
