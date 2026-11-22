using System;
using System.Linq;
using System.Windows.Forms;
using MemberManagementSystem.Features.InitializeMemberDatabase;
using MemberManagementSystem.Features.GetMembers;
using MemberManagementSystem.Features.CreateMember;
using MemberManagementSystem.Features.UpdateMember;
using MemberManagementSystem.Features.DeleteMember;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace MemberManagementSystem;

public partial class Main : Form
{
    private readonly GetMembersService getMembers;

    private readonly CreateMemberService createMember;

    private readonly UpdateMemberService updateMember;

    private readonly DeleteMemberService deleteMember;

    private long id;

    private bool isDoubleClick;

    public Main() : this(
        AppServices.Provider.GetRequiredService<InitializeMemberDatabaseService>(),
        AppServices.Provider.GetRequiredService<GetMembersService>(),
        AppServices.Provider.GetRequiredService<CreateMemberService>(),
        AppServices.Provider.GetRequiredService<UpdateMemberService>(),
        AppServices.Provider.GetRequiredService<DeleteMemberService>())
    {
    }

    public Main(
        InitializeMemberDatabaseService initialize,
        GetMembersService getMembers,
        CreateMemberService createMember,
        UpdateMemberService updateMember,
        DeleteMemberService deleteMember)
    {
        #region Initialize Main

        this.getMembers = getMembers;
        this.createMember = createMember;
        this.updateMember = updateMember;
        this.deleteMember = deleteMember;

        InitializeComponent();

        var result = initialize.Execute(new());

        if (!result.IsSuccess)
            MessageBox.Show(result.Message);

        #endregion
    }

    private void ReadData()
    {
        #region Prepare operation data

        var result = getMembers.Execute(new());

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Apply operation changes

        dataGridView1.DataSource = result.Data.Members.ToList();

        dataGridView1.Columns[nameof(GetMembersItem.Id)].Visible = false;

        dataGridView1.Columns[nameof(GetMembersItem.Firstname)].HeaderText = "Firstname";

        dataGridView1.Columns[nameof(GetMembersItem.Lastname)].HeaderText = "Lastname";

        #endregion

        #region Process items

        foreach (DataGridViewColumn column in dataGridView1.Columns)
            column.AutoSizeMode = column.Name == nameof(GetMembersItem.Address) ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.AllCells;

        #endregion

        #region Apply operation changes

        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        #endregion
    }

    private void Main_Load(object sender, EventArgs e) => ReadData();

    private GetMembersItem SelectedMember() => dataGridView1.SelectedRows.Count == 0 ? null : dataGridView1.SelectedRows[0].DataBoundItem as GetMembersItem;

    private void Edit(object sender, DataGridViewCellEventArgs e)
    {
        #region Prepare operation data

        var member = SelectedMember();

        #endregion

        #region Validate input

        if (member == null)
            return;

        #endregion

        #region Apply operation changes

        id = member.Id;

        txt_firstname.Text = member.Firstname;

        txt_lastname.Text = member.Lastname;

        txt_address.Text = member.Address;

        txt_age.Text = member.Age;

        cbox_gender.SelectedIndex = cbox_gender.FindStringExact(member.Gender);

        isDoubleClick = true;

        #endregion
    }

    private void GetIdToDelete(object sender, DataGridViewCellEventArgs e)
    {
        #region Apply operation changes

        id = SelectedMember()?.Id ?? 0;

        isDoubleClick = false;

        ClearInputs();

        #endregion
    }

    private void ClearInputs()
    {
        #region Apply operation changes

        txt_firstname.Clear();

        txt_lastname.Clear();

        txt_address.Clear();

        txt_age.Clear();

        cbox_gender.SelectedItem = null;

        #endregion
    }

    private void Clear(object sender, EventArgs e)
    {
        #region Apply operation changes

        id = 0;

        isDoubleClick = false;

        ClearInputs();

        dataGridView1.ClearSelection();

        dataGridView1.CurrentCell = null;

        #endregion
    }
}
