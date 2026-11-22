using BusinessPracticeSystem.Shared.Database;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public sealed partial class PartyMaintenanceForm : Form
{
    #region Editing state

    private readonly IServiceProvider services;

    private readonly string scope;

    private readonly string partyType;

    private string? selectedId;

    private long revision;

    private string operationId = Guid.NewGuid().ToString();

    private bool binding;

    #endregion

    public PartyMaintenanceForm(IServiceProvider services) : this(
        services,
        services
        .GetRequiredService<PracticeContext>()
        .Scope(
        8),
        "Customer")
    {
    }

    public PartyMaintenanceForm(IServiceProvider services, string scope, string partyType)
    {
        #region Initialize a separately owned maintenance workflow

        this.services = services;
        this.scope = scope;
        this.partyType = partyType;

        InitializeComponent();

        Text = partyType + " practice records";

        Shown += async (_, _) => await RefreshParties();

        refresh.Click += async (_, _) => await RefreshParties();

        save.Click += async (_, _) => await SavePracticeParty();

        fresh.Click += (_, _) =>
        {
            selectedId = null;

            revision = 0;

            reference.Clear();

            partyName.Clear();

            operationId = Guid.NewGuid().ToString();
        };

        grid.SelectionChanged += (_, _) => SelectParty();

        reference.TextChanged += (_, _) => InputChanged();

        partyName.TextChanged += (_, _) => InputChanged();

        #endregion
    }

    private void InputChanged()
    {
        #region Preserve operation identity until edited input is intentional

        if (!binding)
            operationId = Guid.NewGuid().ToString();

        #endregion
    }

    private async Task RefreshParties()
    {
        #region Read only the selected title and party type

        var request = new GetPracticePartiesRequest(scope, partyType);
        var result = await Task.Run(
            () => services
            .GetRequiredService<PartyMaintenanceGetPracticePartiesService>()
            .GetPracticeParties(
            request));

        if (IsDisposed)
            return;

        status.Text = result.Message;

        if (result.IsSuccess)
            grid.DataSource = result.Data.Parties.ToList();

        #endregion
    }

    private void SelectParty()
    {
        #region Bind the selected revision without generating edited data

        if (grid.CurrentRow?.DataBoundItem is not PartyChoice party)
            return;

        binding = true;

        selectedId = party.PartyId;

        revision = party.Revision;

        reference.Text = party.Reference;

        partyName.Text = party.Name;

        binding = false;

        operationId = Guid.NewGuid().ToString();

        #endregion
    }

    private async Task SavePracticeParty()
    {
        #region Submit the named immutable request through its own action

        var request = new SavePracticePartyRequest(
            scope,
            operationId,
            selectedId,
            revision,
            partyType,
            reference.Text,
            partyName.Text);

        save.Enabled = false;

        var result = await Task.Run(
            () => services
            .GetRequiredService<PartyMaintenanceSavePracticePartyService>()
            .SavePracticeParty(
            request));

        if (IsDisposed)
            return;

        save.Enabled = true;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            selectedId = result.Data.PartyId;

            revision = result.Data.Revision;

            operationId = Guid.NewGuid().ToString();

            await RefreshParties();
        }

        #endregion
    }
}
