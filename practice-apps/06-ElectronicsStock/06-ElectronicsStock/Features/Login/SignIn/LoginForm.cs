namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed class LoginForm : Form
{
    private readonly LoginSignInService _signIn;

    private readonly IServiceProvider _services;

    private readonly TechHubSession _session;

    private readonly TextBox _username = new()
    {
        PlaceholderText = "Username"
    };

    private readonly TextBox _password = new()
    {
        UseSystemPasswordChar = true,
        PlaceholderText = "Password"
    };

    private readonly Label _error = TechHubUi.Status();

    public LoginForm(LoginSignInService signIn, IServiceProvider services, TechHubSession session)
    {
        #region Build the native sign-in screen

        _signIn = signIn;

        _services = services;

        _session = session;

        TechHubUi.SetTheme(this, "Sign in", new(508, 410));

        StartPosition = FormStartPosition.CenterScreen;

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        var body = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(
            body,
            new TechHubBanner("TechHub Electronics", "Stock and sales workspace"),
            SizeType.Absolute,
            126);

        TechHubUi.AddField(body, "Username", _username);

        TechHubUi.AddField(body, "Password", _password);

        var button = TechHubUi.Button("Sign in", primary: true);
        button.Dock = DockStyle.Fill;
        button.Click += (_, _) => SignIn();

        AcceptButton = button;

        TechHubUi.AddRow(body, button);

        TechHubUi.AddRow(body, _error);

        Controls.Add(body);

        #endregion
    }

    private void SignIn()
    {
        #region Authenticate, then open the operator's workspace

        var result = _signIn.SignIn(new(_username.Text.Trim(), _password.Text));

        if (result.Data is not { } auth)
        {
            TechHubUi.SetStatus(_error, result.Error?.Reason ?? "Invalid username or password.", true);

            return;
        }

        var dashboard = _services.GetRequiredService<DashboardForm>();

        dashboard.SetOperator(auth.FullName, auth.Role);

        dashboard.FormClosed += (_, _) =>
        {
            _session.SignOut();

            if (dashboard.SignOutRequested)
            {
                _password.Clear();

                TechHubUi.SetStatus(_error, "");

                Show();

                _username.Focus();
            }
            else
            {
                Close();
            }
        };

        Hide();

        dashboard.Show();

        #endregion
    }
}
