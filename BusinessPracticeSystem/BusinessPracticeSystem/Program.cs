using BusinessPracticeSystem.Features.Home.CollectionHome;
using BusinessPracticeSystem.Features.Practice.PracticeSetup;
using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace BusinessPracticeSystem;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        #region Parse startup without mutating data

        var parsed = ParseArguments(args);

        if (parsed.IsError)
        {
            Console.Error.WriteLine(parsed.Message);

            return 2;
        }

        #endregion

        #region Start only the selected explicit workflow

        try
        {
            var context = PracticeDefaults.Context(parsed.Data.Workspace);
            using var services = AppServices.Build(context);

            if (parsed.Data.Create)
                return CreatePracticeWorkspaceStartupEntryPoint.CreatePracticeWorkspace(
                    services,
                    parsed.Data.FixtureVersion);

            ApplicationConfiguration.Initialize();

            if (parsed.Data.Title is int title)
                return services.GetRequiredService<PracticeNavigation>().ShowTitle(title, context.Workspace) ? 0 : 2;

            Application.Run(services.GetRequiredService<CollectionHomeForm>());

            return 0;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);

            return 2;
        }

        #endregion
    }

    public static Result<StartupChoice> ParseArguments(string[] args)
    {
        #region Validate the documented startup interface

        var values = new Dictionary<string, string>();
        var create = false;

        for (var index = 0; index < args.Length; index++)
        {
            var option = args[index];

            if (option == "--create-practice")
            {
                if (create)
                    return Result<StartupChoice>.ValidationError("Duplicate create option.");

                create = true;

                continue;
            }

            if (option is not ("--workspace" or "--title" or "--fixture-version") || values.ContainsKey(option)
                || index + 1 >= args.Length)
                return Result<StartupChoice>.ValidationError(
                    "Use unique --workspace, --title and --fixture-version options with values.");

            values.Add(option, args[++index]);
        }

        var workspace = values.GetValueOrDefault("--workspace", "demo");

        if (!Regex.IsMatch(workspace, "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$"))
            return Result<StartupChoice>.ValidationError("Workspace must be a simple name, not a path.");

        int? title = null;

        if (values.TryGetValue("--title", out var titleText))
        {
            if (!int.TryParse(titleText, out var number) || number < 1 || number > 20
                || !values.ContainsKey(
                "--workspace")
                || create)
                return Result<StartupChoice>.ValidationError(
                    "Select title 1–20 with --workspace; creation is a separate command.");

            title = number;
        }

        if ((create && (!values.ContainsKey("--workspace") || values.GetValueOrDefault("--fixture-version") != "1"))
            || (!create
            && values.ContainsKey(
            "--fixture-version")))
            return Result<StartupChoice>.ValidationError("Create requires --workspace <name> --fixture-version 1.");

        return Result<StartupChoice>.Success(new(create, workspace, title, 1));

        #endregion
    }
}
