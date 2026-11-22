using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;
using PayrollSystem.Features.GetEmployees;
using PayrollSystem.Features.GetEmployeeDetails;
using PayrollSystem.Features.CreateEmployee;
using PayrollSystem.Features.UpdateEmployee;
using PayrollSystem.Features.DeleteEmployee;

namespace PayrollSystem;

public partial class frm_Employees : Form
{
    private readonly GetEmployeesService getEmployees;

    private readonly GetEmployeeDetailsService getEmployee;

    private readonly CreateEmployeeService createEmployee;

    private readonly UpdateEmployeeService updateEmployee;

    private readonly DeleteEmployeeService deleteEmployee;

    private bool binding = true;

    public frm_Employees() : this(AppServices.Provider)
    {
    }

    public frm_Employees(IServiceProvider services)
    {
        #region Initialize frm Employees

        getEmployees = services.GetRequiredService<GetEmployeesService>();

        getEmployee = services.GetRequiredService<GetEmployeeDetailsService>();

        createEmployee = services.GetRequiredService<CreateEmployeeService>();

        updateEmployee = services.GetRequiredService<UpdateEmployeeService>();

        deleteEmployee = services.GetRequiredService<DeleteEmployeeService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void btnempnew_Click(object sender, EventArgs e)
    {
        #region btnempnew Click

        binding = true;

        try
        {
            FormPresentation.ClearTextFields(GroupBox10);

            FormPresentation.ClearTextFields(GroupBox9);

            txtcode.Clear();
        }
        finally
        {
            binding = false;
        }

        btnempsave.Enabled = true;

        btnempupdate.Enabled = false;

        list_Employee();

        #endregion
    }

    private void list_Employee()
    {
        #region list Employee

        var result = getEmployees.Execute(new(txtempsearch.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtgemplist.DataSource = result.Data.Table;

        FormPresentation.WrapGrid(dtgemplist);

        #endregion
    }

    private void frm_Employees_Load(object sender, EventArgs e) => btnempnew_Click(sender, e);

    private void txtempsearch_TextChanged(object sender, EventArgs e) => list_Employee();

    private void btn_edit_Click(object sender, EventArgs e)
    {
        #region btn edit Click

        if (dtgemplist.CurrentRow == null || dtgemplist.CurrentRow.IsNewRow)
            return;

        txtcode.Text = Convert.ToString(dtgemplist.CurrentRow.Cells[0].Value);

        TabControl2.SelectedTab = TabPage6;

        #endregion
    }
}
