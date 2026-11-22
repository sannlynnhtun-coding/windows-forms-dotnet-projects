using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotSales;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void btnAdd_Click(object sender, EventArgs e)
    {
        #region btn Add Click

        int.TryParse(txtbalanceamount.Text, out int balance);

        var entries = schedule.Select(x => new AddPlotInstallmentExisting(x.Number, x.Amount)).ToArray();
        var result = services.GetRequiredService<PlotSalesAddPlotInstallmentService>().AddPlotInstallment(
            new(
            balance,
            entries,
            txtinstallment.Text,
            dtpInvoiceDate.Value));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var value = result.Data;

        schedule.Add(new(value.Number, value.Date, value.Amount));

        dgvinstallment.AllowUserToAddRows = false;
        dgvinstallment.ReadOnly = true;

        dgvinstallment.Rows.Add(value.Number, value.Date, value.Amount);

        txttotalinstallmentamount.Text = value.Total.ToString();

        txtremainingamount.Text = value.Remaining.ToString();

        txtinstallmentno.Text = (value.Number + 1).ToString();

        txtinstallment.Clear();

        #endregion
    }
}
