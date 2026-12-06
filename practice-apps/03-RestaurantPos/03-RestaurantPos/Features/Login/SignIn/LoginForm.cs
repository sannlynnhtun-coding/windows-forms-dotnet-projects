using RestaurantPos.Features.Login.SignIn;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class LoginForm : Form
{
    private readonly PosSession _session;

    private readonly LoginSignInService _signIn;

    private readonly IServiceProvider _services;

    private readonly TextBox _usernameBox = new();

    private readonly TextBox _passwordBox = new();

    private readonly Button _loginButton = new();

    private readonly Label _errorLabel = new();

    public LoginForm(LoginSignInService signIn, IServiceProvider services, PosSession session)
    {
        _session = session;

        _signIn = signIn;

        _services = services;

        Text = "Bistro POS — Sign In";

        Width = 420;

        Height = 320;

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        StartPosition = FormStartPosition.CenterScreen;

        BackColor = Color.FromArgb(245, 243, 236);

        Font = new Font("Segoe UI", 9.5f);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.FromArgb(37, 76, 58)
        };
        var title = new Label
        {
            Text = "Bistro Restaurant POS",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 18)
        };

        header.Controls.Add(title);

        _usernameBox.PlaceholderText = "Username (waiter or manager)";
        _usernameBox.Text = "waiter";
        _usernameBox.Location = new Point(24, 92);
        _usernameBox.Width = 356;

        _passwordBox.PlaceholderText = "Password";
        _passwordBox.Text = "waiter123";
        _passwordBox.UseSystemPasswordChar = true;
        _passwordBox.Location = new Point(24, 130);
        _passwordBox.Width = 356;

        _loginButton.Text = "Sign In to Dashboard";
        _loginButton.Location = new Point(24, 174);
        _loginButton.Size = new Size(356, 38);
        _loginButton.FlatStyle = FlatStyle.Flat;

        _loginButton.FlatAppearance.BorderSize = 0;

        _loginButton.BackColor = Color.FromArgb(37, 76, 58);
        _loginButton.ForeColor = Color.White;
        _loginButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _loginButton.Click += (_, _) => OnLogin();

        _errorLabel.Location = new Point(24, 224);
        _errorLabel.Size = new Size(356, 36);
        _errorLabel.ForeColor = Color.FromArgb(190, 18, 60);

        Controls.AddRange(new Control[] { header, _usernameBox, _passwordBox, _loginButton, _errorLabel });
    }

    private void OnLogin()
    {
        var result = _signIn.SignIn(new(_usernameBox.Text.Trim(), _passwordBox.Text));
        var auth = result.Data;

        if (!result.IsSuccess || auth is null)
        {
            _errorLabel.Text = result.Error?.Reason ?? "Invalid username or password.";

            return;
        }

        _session.SignIn(auth.Role, auth.FullName);

        Hide();

        var dashboard = _services.GetRequiredService<DashboardForm>();

        dashboard.SetOperator(auth.FullName, auth.Role);

        dashboard.FormClosed += (_, _) => Close();

        dashboard.Show();
    }
}
