using System;
using System.Windows.Forms;

namespace SchoolLibrarySystem;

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

        MessageBox.Show("Welcome to Library System");

        frm.enabled_menu();

        Close();

        #endregion
    }
}
