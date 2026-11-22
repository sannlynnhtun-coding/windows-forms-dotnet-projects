using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;
using PayrollSystem.Features.GetUsers;
using PayrollSystem.Features.CreateUser;
using PayrollSystem.Features.UpdateUser;
using PayrollSystem.Features.DeleteUser;

namespace PayrollSystem;

public partial class frm_user : Form
{
    private readonly GetUsersService getUsers;

    private readonly CreateUserService createUser;

    private readonly UpdateUserService updateUser;

    private readonly DeleteUserService deleteUser;

    public frm_user() : this(AppServices.Provider)
    {
    }

    public frm_user(IServiceProvider services)
    {
        #region Initialize frm user

        getUsers = services.GetRequiredService<GetUsersService>();

        createUser = services.GetRequiredService<CreateUserService>();

        updateUser = services.GetRequiredService<UpdateUserService>();

        deleteUser = services.GetRequiredService<DeleteUserService>();

        InitializeComponent();

        #endregion
    }

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        bool success = btnsave.Text == "Add" ? CreateCurrentUser() : UpdateCurrentUser();

        if (success)
            frm_user_Load(sender, e);

        #endregion
    }

    private void frm_user_Load(object sender, EventArgs e)
    {
        #region frm user Load

        var result = getUsers.Execute(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtg_userList.DataSource = result.Data.Table;

        lbl_id.Text = "id";

        btnsave.Text = "Add";

        FormPresentation.ClearTextFields(GroupBox11);

        #endregion
    }

    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        if (dtg_userList.CurrentRow == null || dtg_userList.CurrentRow.IsNewRow)
            return;

        lbl_id.Text = Convert.ToString(dtg_userList.CurrentRow.Cells[0].Value);

        txtname.Text = Convert.ToString(dtg_userList.CurrentRow.Cells[1].Value);

        txtuser.Text = Convert.ToString(dtg_userList.CurrentRow.Cells[2].Value);

        btnsave.Text = "Save";

        #endregion
    }

    private void Button6_Click(object sender, EventArgs e) => frm_user_Load(sender, e);
}
