#nullable enable
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Shared;

public static class DevCode
{
    #region Workflow contract lookup

    public static Type WorkflowModelType(this Assembly assembly, string action, string model)
    {
        #region Resolve the declared model owner

        var owner = WorkflowOwnership.Actions[(assembly.GetName().Name ?? string.Empty, action)];
        var type = assembly.GetType(owner.Namespace + "." + model);

        if (type is null)
            throw new TypeLoadException(owner.Namespace + "." + model);

        return type;

        #endregion
    }

    public static Type WorkflowServiceType(this Assembly assembly, string action)
    {
        #region Resolve the declared action service

        var owner = WorkflowOwnership.Actions[(assembly.GetName().Name ?? string.Empty, action)];
        var type = assembly.GetType(owner.Service);

        if (type is null)
            throw new TypeLoadException(owner.Service);

        return type;

        #endregion
    }

    #endregion

    #region Workflow integration fixtures

    public static object CreateWorkflowModel(this Assembly assembly, string action, string model, params object?[] args)
    {
        #region Construct the declared model

        var value = Activator.CreateInstance(assembly.WorkflowModelType(action, model), args);

        if (value is null)
            throw new InvalidOperationException("The model constructor returned null: " + model);

        return value;

        #endregion
    }

    public static object CreateWorkflowService(this Assembly assembly, string action, params object?[] args)
    {
        #region Construct the declared service

        var value = Activator.CreateInstance(assembly.WorkflowServiceType(action), args);

        if (value is null)
            throw new InvalidOperationException("The service constructor returned null: " + action);

        return value;

        #endregion
    }

    public static object ExecuteWorkflowAction(this object service, object request)
    {
        #region Invoke the existing action identifier

        var action = request.GetType().Name[..^"Request".Length];
        var method = service.GetType().GetMethod(action);

        if (method is null)
            throw new MissingMethodException(service.GetType().FullName, action);

        var value = method.Invoke(service, [request]);

        if (value is null)
            throw new InvalidOperationException("The action returned a null result: " + action);

        return value;

        #endregion
    }

    public static object CreateNamedWorkflowRequest(
        this Assembly assembly,
        string action,
        params (string Name, object? Value)[] entries)
    {
        #region Bind named integration fixture values

        var values = entries.ToDictionary(entry => entry.Name, entry => entry.Value, StringComparer.OrdinalIgnoreCase);
        var type = assembly.WorkflowModelType(action, action + "Request");
        var args = type
            .GetConstructors()
            .Single(constructor => constructor.IsPublic)
            .GetParameters()
            .Select(
            parameter =>
        {
            var name = parameter.Name;

            if (name is null)
                throw new InvalidOperationException("The request parameter has no name.");

            return values.TryGetValue(name, out var value) ? value
                : parameter.ParameterType == typeof(string) ? ""
                : parameter.ParameterType == typeof(DateTime) ? DateTime.Today
                : parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType)
                : null;
        })
            .ToArray();

        return assembly.CreateWorkflowModel(action, type.Name, args);

        #endregion
    }

    #endregion

    #region Reflected result inspection

    public static object? ReadProperty(this object value, string name)
    {
        #region Resolve the property contract

        var property = value.GetType().GetProperty(name);

        if (property is null)
            throw new MissingMemberException(value.GetType().FullName, name);

        return property.GetValue(value);

        #endregion
    }

    public static object? ResultData(this object result) => result.ReadProperty("Data");

    public static bool ResultFlag(this object result, string flag)
    {
        #region Read the declared boolean status

        var value = result.ReadProperty(flag);

        if (value is not bool status)
            throw new InvalidOperationException("The result flag is not boolean: " + flag);

        return status;

        #endregion
    }

    public static Array ToSingletonArray(this object value)
    {
        #region Preserve the fixture element type

        var array = Array.CreateInstance(value.GetType(), 1);

        array.SetValue(value, 0);

        return array;

        #endregion
    }

    #endregion

    #region String validation

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        #region Check for null empty or whitespace text

        return string.IsNullOrWhiteSpace(value);

        #endregion
    }

    public static bool IsNullOrZeroLength([NotNullWhen(false)] this string? value)
    {
        #region Check for null or zero length text

        return string.IsNullOrEmpty(value);

        #endregion
    }

    #endregion
}
