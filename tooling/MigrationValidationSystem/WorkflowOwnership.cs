using System.Reflection;
using System.Text.Json;

internal static class WorkflowOwnership
{
    internal static readonly IReadOnlyDictionary<(string Application, string Action), (string Namespace, string Service)> Actions = Load();

    private static Dictionary<(string, string), (string, string)> Load()
    {
        #region Load the checked workflow ownership manifest

        var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("WorkflowOwnership.json");

        if (resource is null)
            throw new InvalidOperationException("The workflow ownership manifest is missing.");

        using var stream = resource;
        using var document = JsonDocument.Parse(stream);
        var actions = new Dictionary<(string, string), (string, string)>();

        foreach (var project in document.RootElement.GetProperty("projects").EnumerateArray())
        {
            var application = project.GetProperty("application").GetString() ?? string.Empty;

            foreach (var action in project.GetProperty("actions").EnumerateArray())
            {
                var name = action.GetProperty("action").GetString() ?? string.Empty;
                var space = action.GetProperty("namespace").GetString() ?? string.Empty;
                var service = action.GetProperty("serviceType").GetString() ?? string.Empty;

                actions.Add((application, name), (space, service));
            }
        }

        return actions;

        #endregion
    }
}
