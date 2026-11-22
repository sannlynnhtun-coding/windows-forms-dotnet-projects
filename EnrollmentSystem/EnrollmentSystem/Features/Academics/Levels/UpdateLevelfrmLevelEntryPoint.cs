using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Levels;

namespace EnrollmentSystem;

public partial class frmLevel
{
    private void UpdateRecord()
    {
        #region Prepare result

        var result = services.GetRequiredService<LevelsUpdateLevelService>().UpdateLevel(new(id, txtLevel.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            frmLevel_Load(this, EventArgs.Empty);

        #endregion
    }
}
