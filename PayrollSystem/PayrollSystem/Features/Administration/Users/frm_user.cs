using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;
using PayrollSystem.Features.Administration.Users;

namespace PayrollSystem;

public partial class frm_user : Form
{
    private readonly UsersGetUsersService getUsers;

    private readonly UsersCreateUserService createUser;

    private readonly UsersUpdateUserService updateUser;

    private readonly UsersDeleteUserService deleteUser;

    public frm_user() : this(AppServices.Provider)
    {
    }

    public frm_user(IServiceProvider services)
    {
        #region Initialize frm user

        getUsers = services.GetRequiredService<UsersGetUsersService>();

        createUser = services.GetRequiredService<UsersCreateUserService>();

        updateUser = services.GetRequiredService<UsersUpdateUserService>();

        deleteUser = services.GetRequiredService<UsersDeleteUserService>();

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

        var result = getUsers.GetUsers(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtg_userList.DataSource = result.Data.Table;

        lbl_id.Text = "id";

        btnsave.Text = "Add";

        GroupBox11.ClearTextFields();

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
