using System.Reflection;

internal sealed class BusinessPracticeFixture : IDisposable
{
    #region Fixture state

    internal Assembly App
    {
        get;
    }

    internal string Root
    {
        get;
    } = Path.Combine(
        Path.GetTempPath(),
        "WindowsFormsPracticeChecks",
        Guid
        .NewGuid()
        .ToString(
        "N"));

    internal object Context
    {
        get;
    }

    #endregion

    internal BusinessPracticeFixture(Assembly app)
    {
        #region Create an isolated fixture context

        App = app;

        Directory.CreateDirectory(Root);

        Context = New("Shared.Database.PracticeContext", Root, "review", new DateOnly(2026, 11, 23), "branch-a");

        #endregion
    }

    internal object New(string name, params object[] args)
    {
        #region Construct an explicit application type

        var type = App.GetType("BusinessPracticeSystem." + name, true);

        return Activator.CreateInstance(type, args);

        #endregion
    }

    internal object Call(object target, string method, params object[] args)
    {
        #region Invoke a known test contract

        var member = target.GetType().GetMethod(method);
        var supplied = args.ToList();

        while (supplied.Count < member.GetParameters().Length)
            supplied.Add(member.GetParameters()[supplied.Count].DefaultValue);

        try
        {
            return member.Invoke(target, supplied.ToArray());
        }
        catch (TargetInvocationException ex)
        {
            throw new InvalidOperationException("Application contract failed: " + method, ex.InnerException);
        }

        #endregion
    }

    internal static void Require(bool condition, string description)
    {
        #region Check the observed outcome

        if (!condition)
            throw new InvalidOperationException(description);

        Console.WriteLine("PASS " + description);

        #endregion
    }

    public void Dispose()
    {
        #region Retain disposable data for diagnostic inspection

        Console.WriteLine("Fixture retained: " + Root);

        #endregion
    }
}
