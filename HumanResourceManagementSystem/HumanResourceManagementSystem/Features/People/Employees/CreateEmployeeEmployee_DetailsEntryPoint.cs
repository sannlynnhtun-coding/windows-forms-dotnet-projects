using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Employees;

namespace HumanResourceManagementSystem;

public partial class Employee_Details
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<EmployeesCreateEmployeeService>().CreateEmployee(
            new(
            txtempid.Text,
            Convert.ToString(cmb1.SelectedValue),
            txtfind.Text,
            cmbconf.Text,
            txtfname.Text,
            txtlname.Text,
            txtfullname.Text,
            cbgender.Text,
            cmbsta.Text,
            dateTimePicker1.Value,
            txtaddress.Text,
            txtcity.Text,
            txtcountry.Text,
            txtbisnum.Text,
            txthomenum.Text,
            txtnote.Text,
            txtdesig.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
