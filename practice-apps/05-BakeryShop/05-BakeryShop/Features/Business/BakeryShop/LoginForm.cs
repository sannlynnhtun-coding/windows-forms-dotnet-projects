namespace BakeryShop.Features.Business.BakeryShop;

public sealed class LoginForm : Form
{
    private readonly BakerySession _session;

    private readonly IServiceScopeFactory _scopes;

    private readonly TextBox _username = new();

    private readonly TextBox _password = new()
    {
        UseSystemPasswordChar = true
    };

    private readonly Label _feedback = BakeryUi.Feedback();

    public LoginForm(BakerySession session, IServiceScopeFactory scopes)
    {
        #region Present the GoldenCrust sign-in

        _session = session;

        _scopes = scopes;

        var panel = BakeryUi.Fields();

        panel.AddField("Username", _username);

        panel.AddField("Password", _password);

        var login = BakeryUi.Button("Sign in", (_, _) => SignIn(), true);

        _feedback.ForeColor = BakeryUi.Error;

        panel.Controls.AddRange([login, _feedback]);

        AcceptButton = login;

        BakeryUi.Page(this, "GoldenCrust Bakery", panel, new Size(560, 455));

        StartPosition = FormStartPosition.CenterScreen;

        _username.Select();

        #endregion
    }

    private void SignIn()
    {
        #region Open the bakery only after practice sign-in succeeds

        if (!_session.TrySignIn(_username.Text.Trim(), _password.Text))
        {
            _feedback.Text = "Invalid username or password.";

            _password.SelectAll();

            _password.Focus();

            return;
        }

        _feedback.Text = "";

        _password.Clear();

        Hide();

        try
        {
            using var scope = _scopes.CreateScope();

            scope.ServiceProvider.GetRequiredService<DashboardForm>().ShowDialog();
        }
        finally
        {
            _session.SignOut();

            Show();

            _username.Focus();
        }

        #endregion
    }
}
