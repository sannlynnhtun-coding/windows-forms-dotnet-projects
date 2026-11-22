using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public sealed partial class CollectionHomeForm : Form
{
    #region Home presentation state

    private readonly IServiceProvider services;

    private readonly PracticeNavigation navigation;

    private IDisposable? ownedProvider;

    #endregion

    public CollectionHomeForm() : this(AppServices.Build())
    {
        #region Own the provider used by parameterless runtime construction

        ownedProvider = services as IDisposable;

        #endregion
    }

    public CollectionHomeForm(IServiceProvider services)
    {
        #region Bind the explicitly registered category entries

        this.services = services;

        navigation = services.GetRequiredService<PracticeNavigation>();

        InitializeComponent();

        workspace.Text = services.GetRequiredService<PracticeContext>().Workspace;

        var result = services.GetRequiredService<CollectionHomeShowCollectionHomeService>().ShowCollectionHome(new());

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            titles.DataSource = result
                .Data
                .Titles
                .Select(
                title => new HomeTitleView(
                title.Id,
                title.Title,
                navigation.HasRoute(title.Id) ? "Available for practice" : "Planned"))
                .ToList();
            titles.DisplayMember = nameof(HomeTitleView.Label);
        }

        open.Click += (_, _) => OpenSelected();

        setup.Click += (_, _) => OpenSetup();

        FormClosed += (_, _) => ownedProvider?.Dispose();

        #endregion
    }

    private void OpenSelected()
    {
        #region Open the selected title in the chosen workspace

        if (titles.SelectedItem is not HomeTitleView title)
            return;

        try
        {
            navigation.ShowTitle(title.Id, workspace.Text.Trim(), this);
        }
        catch (ArgumentException ex)
        {
            status.Text = ex.Message;
        }

        #endregion
    }

    private void OpenSetup()
    {
        #region Preview or create explicit synthetic practice data

        try
        {
            navigation.ShowSetup(workspace.Text.Trim(), this);
        }
        catch (ArgumentException ex)
        {
            status.Text = ex.Message;
        }

        #endregion
    }

    private sealed record HomeTitleView(int Id, string Title, string Status)
    {
        #region Title presentation

        public string Label => $"{Id:00}. {Title}  —  {Status}";

        #endregion
    }
}
