using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public sealed partial class PracticeSetupForm : Form
{
    #region Presentation state

    private readonly IServiceProvider services;

    private string token = "";

    #endregion

    public PracticeSetupForm(IServiceProvider services)
    {
        #region Initialize the setup screen

        this.services = services;

        InitializeComponent();

        Shown += async (_, _) => await Preview();

        create.Click += async (_, _) => await CreateWorkspace();

        reset.Click += async (_, _) => await ResetWorkspace();

        #endregion
    }

    private async Task Preview()
    {
        #region Display the exact workspace and confirmation preview

        var result = await Task.Run(
            () => services
            .GetRequiredService<PracticeSetupShowPracticeSetupService>()
            .ShowPracticeSetup(
            new()));

        if (IsDisposed)
            return;

        message.Text = result.Message;

        if (result.IsSuccess)
        {
            token = result.Data.ConfirmationToken;

            path.Text = result.Data.Workspace + Environment.NewLine + result.Data.Path;

            create.Enabled = !result.Data.Exists;

            reset.Enabled = result.Data.Exists;
        }

        #endregion
    }

    private async Task CreateWorkspace()
    {
        #region Create only a new synthetic workspace

        create.Enabled = false;

        reset.Enabled = false;

        var result = await Task.Run(
            () => services
            .GetRequiredService<PracticeSetupCreatePracticeWorkspaceService>()
            .CreatePracticeWorkspace(
            new()));

        if (IsDisposed)
            return;

        message.Text = result.Message;

        if (result.IsSuccess)
            await Preview();
        else
            create.Enabled = true;

        #endregion
    }

    private async Task ResetWorkspace()
    {
        #region Require explicit confirmation for the previewed data

        if (MessageBox.Show(
            this,
            "Replace this synthetic workspace with fixture version 1? Original data will be retained as a backup.",
            "Reset practice data",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        create.Enabled = false;

        reset.Enabled = false;

        var request = new ResetPracticeWorkspaceRequest(token, true);
        var result = await Task.Run(
            () => services
            .GetRequiredService<PracticeSetupResetPracticeWorkspaceService>()
            .ResetPracticeWorkspace(
            request));

        if (IsDisposed)
            return;

        message.Text = result.Message;

        await Preview();

        #endregion
    }
}
