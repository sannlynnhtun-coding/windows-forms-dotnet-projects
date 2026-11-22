using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetPlotChoices;

namespace RealEstateManagementSystem;

public partial class RECEIPT
{
    private void LoadPlots()
    {
        #region Apply operation changes

        int.TryParse(lblcustid.Text, out int id);

        #endregion

        #region Prepare operation data

        var result = services.GetRequiredService<GetPlotChoicesService>().Execute(new(lblpath.Text, id));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Apply operation changes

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
