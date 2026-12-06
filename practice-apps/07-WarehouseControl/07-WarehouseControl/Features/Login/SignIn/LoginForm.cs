namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed class LoginForm : Form
{
    private readonly LoginSignInService _signIn;

    private readonly IServiceProvider _services;

    private readonly WarehouseSession _session;

    private readonly TextBox _username = new()
    {
        PlaceholderText = "Enter username"
    };

    private readonly TextBox _password = new()
    {
        UseSystemPasswordChar = true
    };

    private readonly Label _error = DocklineUi.Text("");

    public LoginForm(LoginSignInService signIn, IServiceProvider services, WarehouseSession session)
    {
        #region Build the dedicated native sign-in screen

        _signIn = signIn;

        _services = services;

        _session = session;

        DocklineUi.Theme(this, "Sign in", new(500, 390));

        StartPosition = FormStartPosition.CenterScreen;

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        var form = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(
            form,
            new DocklineBanner("Dockline Warehouse", "Sign in to the warehouse workspace."),
            SizeType.Absolute,
            130);

        DocklineUi.AddRow(form, DocklineUi.Field("Username", _username));

        DocklineUi.AddRow(form, DocklineUi.Field("Password", _password));

        var enter = DocklineUi.Button("Sign in", primary: true);
        enter.Dock = DockStyle.Fill;
        enter.Click += (_, _) => SignIn();

        AcceptButton = enter;

        DocklineUi.AddRow(form, enter);

        DocklineUi.AddRow(form, _error);

        Controls.Add(form);

        #endregion
    }

    private void SignIn()
    {
        #region Authenticate the practice account and start its warehouse session

        var result = _signIn.SignIn(new(_username.Text.Trim(), _password.Text));

        if (result.Data is not { } operatorDetails)
        {
            DocklineUi.Status(_error, result.Error!.Reason, true);

            return;
        }

        var dashboard = _services.GetRequiredService<DashboardForm>();

        dashboard.SetOperator(operatorDetails.FullName, operatorDetails.Role);

        dashboard.FormClosed += (_, _) =>
        {
            _session.SignOut();

            if (dashboard.SignOutRequested)
            {
                _password.Clear();

                DocklineUi.Status(_error, "");

                Show();

                _username.Focus();
            }
            else
                Close();
        };

        Hide();

        dashboard.Show();

        #endregion
    }
}
