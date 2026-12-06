using BakeryShop.Features.Login.SignIn;

namespace BakeryShop.Features.Business.BakeryShop;

public sealed class LoginForm : Form
{
    private readonly BakerySession _session;

    private readonly LoginSignInService _signIn;

    private readonly IServiceScopeFactory _scopes;

    private readonly TextBox _username = new();

    private readonly TextBox _password = new()
    {
        UseSystemPasswordChar = true
    };

    private readonly Label _feedback = BakeryUi.Feedback();

    public LoginForm(LoginSignInService signIn, BakerySession session, IServiceScopeFactory scopes)
    {
        #region Present the GoldenCrust sign-in

        _session = session;

        _signIn = signIn;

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

        var result = _signIn.SignIn(new(_username.Text, _password.Text));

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
