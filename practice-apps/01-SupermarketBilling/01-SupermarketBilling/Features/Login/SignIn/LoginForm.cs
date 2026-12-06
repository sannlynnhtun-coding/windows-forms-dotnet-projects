using SupermarketBilling.Features.Login.SignIn;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class LoginForm : Form
{
    private readonly LoginSignInService _signIn;

    private readonly IServiceProvider _services;

    private readonly TextBox _usernameBox = new();

    private readonly TextBox _passwordBox = new();

    private readonly Button _loginButton = new();

    private readonly Label _errorLabel = new();

    public LoginForm(LoginSignInService signIn, IServiceProvider services)
    {
        _signIn = signIn;

        _services = services;

        Text = "FreshMart POS — Sign In";

        Width = 420;

        Height = 340;

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        StartPosition = FormStartPosition.CenterScreen;

        BackColor = Color.FromArgb(248, 250, 252);

        Font = new Font("Segoe UI", 9.5f);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.FromArgb(15, 23, 42)
        };
        var title = new Label
        {
            Text = "FreshMart Terminal #04",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 16)
        };
        var subtitle = new Label
        {
            Text = "Sign in to open shift & access POS register",
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(24, 42)
        };

        header.Controls.AddRange(new Control[] { title, subtitle });

        _usernameBox.PlaceholderText = "Username (manager or cashier)";
        _usernameBox.Text = "manager";
        _usernameBox.Location = new Point(24, 96);
        _usernameBox.Width = 356;

        _passwordBox.PlaceholderText = "Password";
        _passwordBox.Text = "manager123";
        _passwordBox.UseSystemPasswordChar = true;
        _passwordBox.Location = new Point(24, 134);
        _passwordBox.Width = 356;

        _loginButton.Text = "Start Shift & Go to Dashboard";
        _loginButton.Location = new Point(24, 178);
        _loginButton.Size = new Size(356, 38);
        _loginButton.FlatStyle = FlatStyle.Flat;

        _loginButton.FlatAppearance.BorderSize = 0;

        _loginButton.BackColor = Color.FromArgb(5, 150, 105);
        _loginButton.ForeColor = Color.White;
        _loginButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _loginButton.Click += (_, _) => OnLogin();

        _errorLabel.Location = new Point(24, 228);
        _errorLabel.Size = new Size(356, 40);
        _errorLabel.ForeColor = Color.FromArgb(190, 18, 60);

        Controls.AddRange(
            new Control[]
        {
            header,
            _usernameBox,
            _passwordBox,
            _loginButton,
            _errorLabel
        });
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

        Hide();

        var dashboard = _services.GetRequiredService<DashboardForm>();

        dashboard.SetOperator(auth.FullName, auth.Role);

        dashboard.FormClosed += (_, _) => Close();

        dashboard.Show();
    }
}
