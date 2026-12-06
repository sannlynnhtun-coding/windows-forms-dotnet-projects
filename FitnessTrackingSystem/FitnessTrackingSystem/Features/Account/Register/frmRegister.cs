namespace FitnessTrackingApp;

public partial class frmRegister : Form
{
    private readonly AccountRegisterService register;

    internal frmRegister(AccountRegisterService register)
    {
        InitializeComponent();

        this.register = register;
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        #region Validate the password and register the account

        string username = txtUsername.Text;
        string password = txtPassword.Text;

        if (password != txtConfirmPassword.Text)
        {
            MessageBox.Show("Password does not match.");

            return;
        }

        try
        {
            var result = register.Register(new RegisterRequest(username, password));

            MessageBox.Show(result.Message);

            if (result.IsSuccess)
                Close();
        }
        catch (Exception exception)
        {
            Trace.TraceError("btnRegister_Click could not register the account ({0}).", exception.GetType().Name);

            MessageBox.Show("Could not register. Check the database connection and try again.");
        }

        #endregion
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }
}
