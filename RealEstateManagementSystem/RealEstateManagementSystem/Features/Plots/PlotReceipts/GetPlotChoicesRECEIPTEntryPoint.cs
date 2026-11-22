using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.PlotLookups;

namespace RealEstateManagementSystem;

public partial class RECEIPT
{
    private void LoadPlots()
    {
        #region Try parse

        int.TryParse(lblcustid.Text, out int id);

        #endregion

        #region Prepare result

        var result = services.GetRequiredService<PlotLookupsGetPlotChoicesService>().GetPlotChoices(
            new(
            lblpath.Text,
            id));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Configure plot choices

        plotChoices = result.Data.Table;

        cmbPlotNo.Items.Clear();

        cmbSurveyNo.Items.Clear();

        cmbPlotSellId.Items.Clear();

        #endregion

        #region Process items

        foreach (string value in plotChoices.AsEnumerable().Select(row => Convert.ToString(row["PLOTNO"])).Distinct())
            cmbPlotNo.Items.Add(value);

        #endregion
    }
}
