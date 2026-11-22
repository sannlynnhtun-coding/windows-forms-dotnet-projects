using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetEmployeeChoices;

namespace HumanResourceManagementSystem;

public partial class JobHistoryDetails : Form
{
    private readonly IServiceProvider services;

    public JobHistoryDetails() : this(AppServices.Provider)
    {
    }

    public JobHistoryDetails(IServiceProvider services)
    {
        #region Initialize Job History Details

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void JobHistoryDetails_Load(object sender, EventArgs e)
    {
        #region Job History Details Load

        LoadChoices();

        RefreshList();

        #endregion
    }

    private void LoadChoices()
    {
        #region Prepare operation data

        var result0 = services.GetRequiredService<GetEmployeeChoicesService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (result0.IsSuccess)
        {
            cmbemp.DataSource = result0.Data.Table;
            cmbemp.DisplayMember = "Emp_Id";
            cmbemp.ValueMember = "Emp_Id";
        }
        else
            MessageBox.Show(result0.Message);

        #endregion

        #region Prepare operation data

        var result1 = services.GetRequiredService<GetEmployeeChoicesService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (result1.IsSuccess)
        {
            cmbfind.DataSource = result1.Data.Table;
            cmbfind.DisplayMember = "Emp_Id";
            cmbfind.ValueMember = "Emp_Id";
        }
        else
            MessageBox.Show(result1.Message);

        #endregion
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        FormUi.Clear(this);

        #endregion
    }

    private void btclose_Click(object sender, EventArgs e)
    {
        #region btclose Click

        Close();

        #endregion
    }
}
