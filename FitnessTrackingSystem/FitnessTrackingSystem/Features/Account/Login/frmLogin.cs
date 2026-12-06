namespace FitnessTrackingApp;

public partial class frmLogin : Form
{
    private readonly FitnessFeatures features;

    internal frmLogin(FitnessFeatures features)
    {
        InitializeComponent();

        this.features = features;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        #region Validate and authenticate the user

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            MessageBox.Show("Please enter your username.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            txtUsername.Focus();

            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Please enter your password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            txtPassword.Focus();

            return;
        }

        Result<LoginResponse> result;

        try
        {
            result = features.Login.Login(new LoginRequest(username, password));
        }
        catch (Exception exception)
        {
            Trace.TraceError("btnLogin_Click could not load the account ({0}).", exception.GetType().Name);

            MessageBox.Show("Could not log in. Check the database connection and try again.");

            return;
        }

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Show the dashboard and return to login when it closes

        using var main = new frmMain(result.Data.User, features);

        txtUsername.Clear();

        txtPassword.Clear();

        Hide();

        main.ShowDialog();

        Show();

        #endregion
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var register = new frmRegister(features.Register);

        Hide();

        register.ShowDialog();

        Show();
    }

    private void txtPassword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            btnLogin_Click(sender, e);
    }

    private void txtUsername_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            txtPassword.Focus();
    }
}
