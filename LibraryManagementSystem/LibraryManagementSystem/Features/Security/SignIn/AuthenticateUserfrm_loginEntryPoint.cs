using System;
using System.Windows.Forms;

namespace LibraryManagementSystem;

public partial class frm_login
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

        #region Apply operation changes

        Hide();

        new Form1().Show();

        #endregion
    }
}
