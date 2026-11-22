using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;
using PayrollSystem.Features.People.Employees;

namespace PayrollSystem;

public partial class frm_Employees : Form
{
    private readonly EmployeesGetEmployeesService getEmployees;

    private readonly EmployeesGetEmployeeDetailsService getEmployee;

    private readonly EmployeesCreateEmployeeService createEmployee;

    private readonly EmployeesUpdateEmployeeService updateEmployee;

    private readonly EmployeesDeleteEmployeeService deleteEmployee;

    private bool binding = true;

    public frm_Employees() : this(AppServices.Provider)
    {
    }

    public frm_Employees(IServiceProvider services)
    {
        #region Initialize frm Employees

        getEmployees = services.GetRequiredService<EmployeesGetEmployeesService>();

        getEmployee = services.GetRequiredService<EmployeesGetEmployeeDetailsService>();

        createEmployee = services.GetRequiredService<EmployeesCreateEmployeeService>();

        updateEmployee = services.GetRequiredService<EmployeesUpdateEmployeeService>();

        deleteEmployee = services.GetRequiredService<EmployeesDeleteEmployeeService>();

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
            GroupBox10.ClearTextFields();

            GroupBox9.ClearTextFields();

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

        var result = getEmployees.GetEmployees(new(txtempsearch.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtgemplist.DataSource = result.Data.Table;

        dtgemplist.WrapGrid();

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
