using BusinessPracticeSystem.Features.Catalog.PartyMaintenance;
using BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;
using Microsoft.Extensions.DependencyInjection;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.PracticeData;
using BusinessPracticeSystem.Features.Practice.PracticeSetup;

namespace BusinessPracticeSystem.Shared.Presentation;

public sealed record TitleScreenRoute(int Id, Func<IServiceProvider, Form> Create);

public sealed class PracticeNavigation(PracticeContext context, IEnumerable<TitleScreenRoute> routes)
{
    #region Explicit presentation navigation

    public bool HasRoute(int id) => routes.Any(route => route.Id == id);

    public bool ShowTitle(int id, string workspace, IWin32Window? owner = null)
    {
        var route = routes.SingleOrDefault(route => route.Id == id);

        if (route is null)
        {
            MessageBox.Show(
                owner,
                "This title is Planned and has no implemented starting screen yet.",
                "Practice collection");

            return false;
        }

        using var provider = AppServices.Build(ForWorkspace(workspace));
        using var form = route.Create(provider);

        form.ShowDialog(owner);

        return true;
    }

    public void ShowSetup(string workspace, IWin32Window? owner)
    {
        using var provider = AppServices.Build(ForWorkspace(workspace));
        using var form = provider.GetRequiredService<PracticeSetupForm>();

        form.ShowDialog(owner);
    }

    public void ShowCatalog(string workspace, string scope, IWin32Window? owner)
    {
        using var provider = AppServices.Build(ForWorkspace(workspace));
        using var form = new CatalogMaintenanceForm(provider, scope);

        form.ShowDialog(owner);
    }

    public void ShowParties(string workspace, string scope, string type, IWin32Window? owner)
    {
        using var provider = AppServices.Build(ForWorkspace(workspace));
        using var form = new PartyMaintenanceForm(provider, scope, type);

        form.ShowDialog(owner);
    }

    private PracticeContext ForWorkspace(string workspace)
    {
        _ = new WorkspacePaths(context.Root, workspace);

        return context with
        {
            Workspace = workspace,
            BranchId = PracticeFixtures.BranchIdentity(workspace)
        };
    }

    #endregion
}
