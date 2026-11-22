using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Shared.EmploymentLookups;

namespace HumanResourceManagementSystem;

public partial class Payment_Details : Form
{
    private readonly IServiceProvider services;

    public Payment_Details() : this(AppServices.Provider)
    {
    }

    public Payment_Details(IServiceProvider services)
    {
        #region Initialize Payment Details

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void Payment_Details_Load(object sender, EventArgs e)
    {
        #region Apply operation changes

        LoadChoices();

        RefreshList();

        #endregion
    }

    private void LoadChoices()
    {
        #region Prepare result0

        var result0 = services.GetRequiredService<EmploymentLookupsGetEmployeeChoicesService>().GetEmployeeChoices(
            new());

        #endregion

        #region Process conditional steps

        if (result0.IsSuccess)
        {
            cmemp.DataSource = result0.Data.Table;
            cmemp.DisplayMember = "Emp_Id";
            cmemp.ValueMember = "Emp_Id";
        }
        else
            MessageBox.Show(result0.Message);

        #endregion
    }

    private void txtbasic_TextChanged(object sender, EventArgs e) => Calculate();

    private void txtincentive_TextChanged(object sender, EventArgs e) => Calculate();

    private void txtapp_TextChanged(object sender, EventArgs e) => Calculate();

    private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
    {
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        this.ClearInputFields();

        #endregion
    }

    private void btnclose_Click(object sender, EventArgs e)
    {
        #region btnclose Click

        Close();

        #endregion
    }
}
