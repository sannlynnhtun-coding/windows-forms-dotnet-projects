using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetLibraryUsers;
using LibraryManagementSystem.Features.CreateLibraryUser;
using LibraryManagementSystem.Features.UpdateLibraryUser;
using LibraryManagementSystem.Features.DeleteLibraryUser;

namespace LibraryManagementSystem;

public partial class frmUser : Form
{
    private readonly GetLibraryUsersService getUsers;

    private readonly CreateLibraryUserService createUser;

    private readonly UpdateLibraryUserService updateUser;

    private readonly DeleteLibraryUserService deleteUser;

    public frmUser() : this(AppServices.Provider)
    {
    }

    public frmUser(IServiceProvider services)
    {
        #region Initialize frm User

        getUsers = services.GetRequiredService<GetLibraryUsersService>();

        createUser = services.GetRequiredService<CreateLibraryUserService>();

        updateUser = services.GetRequiredService<UpdateLibraryUserService>();

        deleteUser = services.GetRequiredService<DeleteLibraryUserService>();

        InitializeComponent();

        #endregion
    }

    private void frmUser_Load(object sender, EventArgs e) => btn_New_Click(sender, e);

    private void btn_New_Click(object sender, EventArgs e)
    {
        #region btn New Click

        lbl_id.Text = "id";

        txt_name.Clear();

        txt_username.Clear();

        txt_pass.Clear();

        cbo_type.Text = "Administrator";

        btn_update.Enabled = false;

        btn_delete.Enabled = false;

        btn_saveuser.Enabled = true;

        var result = getUsers.Execute(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        FormUi.Bind(dtg_listUser, result.Data.Table);

        if (dtg_listUser.Columns.Count > 0)
            dtg_listUser.Columns[0].Visible = false;

        #endregion
    }

    private void dtg_listUser_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg list User Cell Click

        if (dtg_listUser.CurrentRow == null || dtg_listUser.CurrentRow.IsNewRow)
            return;

        var row = dtg_listUser.CurrentRow;

        lbl_id.Text = Convert.ToString(row.Cells[0].Value);

        txt_name.Text = Convert.ToString(row.Cells[1].Value);

        txt_username.Text = Convert.ToString(row.Cells[2].Value);

        cbo_type.Text = Convert.ToString(row.Cells[3].Value);

        btn_saveuser.Enabled = false;

        btn_update.Enabled = true;

        btn_delete.Enabled = true;

        #endregion
    }

    private void Button1_Click(object sender, EventArgs e) => Close();
}
