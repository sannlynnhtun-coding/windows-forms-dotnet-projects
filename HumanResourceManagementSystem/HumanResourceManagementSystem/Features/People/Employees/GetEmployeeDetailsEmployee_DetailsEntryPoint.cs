using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Employees;

namespace HumanResourceManagementSystem;

public partial class Employee_Details
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<EmployeesGetEmployeeDetailsService>().GetEmployeeDetails(
            new(
            txtfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtempid.Text = Convert.ToString(row["Emp_Id"]);

        cmb1.Text = Convert.ToString(row["Dep_Name"]);

        txtfname.Text = Convert.ToString(row["First_Name"]);

        txtlname.Text = Convert.ToString(row["Last_Name"]);

        txtfullname.Text = Convert.ToString(row["Full_Name"]);

        cbgender.Text = Convert.ToString(row["Sex"]);

        cmbsta.Text = Convert.ToString(row["M_Sta"]);

        dateTimePicker1.Text = Convert.ToString(row["D_O_Birth"]);

        txtnic.Text = Convert.ToString(row["NIC"]);

        cmbconf.Text = Convert.ToString(row["Confirmation"]);

        txtaddress.Text = Convert.ToString(row["Address"]);

        txtcity.Text = Convert.ToString(row["City"]);

        txtcountry.Text = Convert.ToString(row["Country"]);

        txtbisnum.Text = Convert.ToString(row["Business_Number"]);

        txthomenum.Text = Convert.ToString(row["Home_Number"]);

        txtnote.Text = Convert.ToString(row["Basic_sal"]);

        txtdesig.Text = Convert.ToString(row["Designation"]);

        #endregion
    }
}
