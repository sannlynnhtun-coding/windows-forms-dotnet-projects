using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.Security.Registration;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class RegisterForm : Form
{
    private readonly RegistrationRegisterUserService registerUser;

    public RegisterForm() : this(AppServices.Provider.GetRequiredService<RegistrationRegisterUserService>())
    {
    }

    public RegisterForm(RegistrationRegisterUserService registerUser)
    {
        #region Initialize Register Form

        this.registerUser = registerUser;

        InitializeComponent();

        #endregion
    }

    private void btnSubmitReg_Click(object sender, EventArgs e)
    {
        #region btn Submit Reg Click

        var result = registerUser.RegisterUser(
            new(
            txtUserNameReg.Text,
            txtPasswordReg.Text,
            txtNameReg.Text,
            txtSurnameReg.Text,
            txtEmailReg.Text));

        MessageBox.Show(result.Message);

        if (!result.IsSuccess)
            return;

        var main = AppServices.Provider.GetRequiredService<Form1>();

        main.lblHello.Text = "User: " + result.Data.Username;

        main.Show();

        Close();

        #endregion
    }
}
