using CafeBilling.Features.Login.SignIn;

namespace CafeBilling.Features.Business.CafeBilling;

public sealed class LoginForm : Form
{
    private readonly CafeSession _session;

    private readonly LoginSignInService _signIn;

    private readonly IServiceProvider _services;

    private readonly TextBox _username = new()
    {
        Width = 270,
        AccessibleName = "Username"
    };

    private readonly TextBox _password = new()
    {
        Width = 270,
        AccessibleName = "Password",
        UseSystemPasswordChar = true
    };

    private readonly Label _feedback = new()
    {
        AutoSize = true
    };

    public LoginForm(LoginSignInService signInWorkflow, CafeSession session, IServiceProvider services)
    {
        #region Present role-based demo sign-in

        _session = session;

        _signIn = signInWorkflow;

        _services = services;

        var panel = CafeLook.Flow();
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;

        var signIn = CafeLook.Button("Sign in", (_, _) => SignIn(), true);

        panel.Controls.AddRange(
            [
            new Label
            {
                Text = "Username",
                AutoSize = true
            }, _username,
            new Label
            {
                Text = "Password",
                AutoSize = true
            }, _password,
            signIn, _feedback
        ]);

        AcceptButton = signIn;

        CafeLook.Apply(this, "RoastHouse Café sign-in", panel, new Size(490, 370));

        StartPosition = FormStartPosition.CenterScreen;

        #endregion
    }

    private void SignIn()
    {
        #region Start the selected café session

        var result = _signIn.SignIn(new(_username.Text.Trim(), _password.Text));

        if (result.IsFailure)
        {
            _feedback.Text = result.Error.Reason;

            _password.SelectAll();

            _password.Focus();

            return;
        }

        _feedback.Text = "";

        _password.Clear();

        Hide();

        try
        {
            using var dashboard = _services.GetRequiredService<DashboardForm>();

            dashboard.ShowDialog();
        }
        finally
        {
            _session.SignIn("", "");

            Show();

            _username.Focus();
        }

        #endregion
    }
}
