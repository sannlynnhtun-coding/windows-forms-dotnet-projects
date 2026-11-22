using System;
using System.Windows.Forms;

namespace SchoolLibrarySystem;

public partial class frmLogin
{
    private void OK_Click(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = authenticateUser.Execute(new(UsernameTextBox.Text, PasswordTextBox.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Apply operation changes

        MessageBox.Show("Welcome to Library System");

        frm.enabled_menu();

        Close();

        #endregion
    }
}
