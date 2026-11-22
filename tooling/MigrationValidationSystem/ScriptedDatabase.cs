using System.Collections;
using System.Data;
using System.Data.Common;
using System.Reflection;

public class ConnectionFactoryProxy : DispatchProxy
{
    internal Func<DbConnection> Factory;

    protected override object Invoke(MethodInfo method, object[] args) => method.Name == "CreateConnection" ? Factory() : throw new NotSupportedException(
        method.Name);

    internal static object Create(Type contract, Func<DbConnection> factory)
    {
        #region Prepare proxy

        var proxy = DispatchProxy.Create(contract, typeof(ConnectionFactoryProxy));

        #endregion

        #region Configure ((connection factory proxy)proxy)

        ((ConnectionFactoryProxy)proxy).Factory = factory;

        #endregion

        #region Return operation result

        return proxy;

        #endregion
    }
}

internal sealed class ScriptedConnection : DbConnection
{
    internal readonly List<(string Sql, Dictionary<string, object> Parameters)> Calls = [];

    internal Func<string, Dictionary<string, object>, object> Respond;

    internal bool Committed, RolledBack;

    private ConnectionState state;

    public override string ConnectionString
    {
        get;
        set;
    }

    public override string Database => "tests";

    public override string DataSource => "tests";

    public override string ServerVersion => "1";

    public override ConnectionState State => state;

    public override void ChangeDatabase(string name)
    {
    }

    public override void Close() => state = ConnectionState.Closed;

    public override void Open() => state = ConnectionState.Open;

    protected override DbTransaction BeginDbTransaction(IsolationLevel level) => new ScriptedTransaction(this, level);

    protected override DbCommand CreateDbCommand() => new ScriptedCommand(this);

    internal object Run(ScriptedCommand command)
    {
        #region Prepare parameters

        var parameters = new Dictionary<string, object>();

        #endregion

        #region Process items

        foreach (DbParameter parameter in command.Parameters)
        {
            string key = parameter.ParameterName;
            int index = 1;

            while (parameters.ContainsKey(key))
                key = parameter.ParameterName + "." + index++;

            parameters.Add(key, parameter.Value);
        }

        #endregion

        #region Add

        Calls.Add((command.CommandText, parameters));

        #endregion

        #region Return operation result

        return Respond(command.CommandText, parameters);

        #endregion
    }
}

internal sealed class ScriptedTransaction(ScriptedConnection connection, IsolationLevel level) : DbTransaction
{
    public override IsolationLevel IsolationLevel => level;

    protected override DbConnection DbConnection => connection;

    public override void Commit() => connection.Committed = true;

    public override void Rollback() => connection.RolledBack = true;

    protected override void Dispose(bool disposing)
    {
        #region Process conditional steps

        if (disposing && !connection.Committed)
            Rollback();

        #endregion

        #region Dispose base

        base.Dispose(disposing);

        #endregion
    }
}

internal sealed class ScriptedCommand(ScriptedConnection connection) : DbCommand
{
    private readonly ScriptedParameters parameters = new();

    public override string CommandText
    {
        get;
        set;
    }

    public override int CommandTimeout
    {
        get;
        set;
    }

    public override CommandType CommandType
    {
        get;
        set;
    }

    public override bool DesignTimeVisible
    {
        get;
        set;
    }

    public override UpdateRowSource UpdatedRowSource
    {
        get;
        set;
    }

    protected override DbConnection DbConnection
    {
        get;
        set;
    } = connection;

    protected override DbTransaction DbTransaction
    {
        get;
        set;
    }

    protected override DbParameterCollection DbParameterCollection => parameters;

    public override void Cancel()
    {
    }

    public override int ExecuteNonQuery() => Convert.ToInt32(connection.Run(this));

    public override object ExecuteScalar() => connection.Run(this);

    public override void Prepare()
    {
    }

    protected override DbParameter CreateDbParameter() => new ScriptedParameter();

    protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => ((DataTable)connection.Run(this))
        .CreateDataReader();
}

internal sealed class ScriptedParameter : DbParameter
{
    public override DbType DbType
    {
        get;
        set;
    }

    public override ParameterDirection Direction
    {
        get;
        set;
    }

    public override bool IsNullable
    {
        get;
        set;
    }

    public override string ParameterName
    {
        get;
        set;
    }

    public override string SourceColumn
    {
        get;
        set;
    }

    public override object Value
    {
        get;
        set;
    }

    public override bool SourceColumnNullMapping
    {
        get;
        set;
    }

    public override int Size
    {
        get;
        set;
    }

    public override void ResetDbType()
    {
    }
}

internal sealed class ScriptedParameters : DbParameterCollection
{
    private readonly List<DbParameter> values = [];

    public override int Count => values.Count;

    public override object SyncRoot => this;

    public override int Add(object value)
    {
        #region Add

        values.Add((DbParameter)value);

        #endregion

        #region Return operation result

        return values.Count - 1;

        #endregion
    }

    public override void AddRange(Array entries)
    {
        #region Add Range

        foreach (var value in entries)
            Add(value);

        #endregion
    }

    public override void Clear() => values.Clear();

    public override bool Contains(object value) => values.Contains((DbParameter)value);

    public override bool Contains(string name) => values.Any(p => p.ParameterName == name);

    public override void CopyTo(Array array, int index) => ((ICollection)values).CopyTo(array, index);

    public override IEnumerator GetEnumerator() => values.GetEnumerator();

    public override int IndexOf(object value) => values.IndexOf((DbParameter)value);

    public override int IndexOf(string name) => values.FindIndex(p => p.ParameterName == name);

    public override void Insert(int index, object value) => values.Insert(index, (DbParameter)value);

    public override void Remove(object value) => values.Remove((DbParameter)value);

    public override void RemoveAt(int index) => values.RemoveAt(index);

    public override void RemoveAt(string name) => values.RemoveAt(IndexOf(name));

    protected override DbParameter GetParameter(int index) => values[index];

    protected override DbParameter GetParameter(string name) => values[IndexOf(name)];

    protected override void SetParameter(int index, DbParameter value) => values[index] = value;

    protected override void SetParameter(string name, DbParameter value) => values[IndexOf(name)] = value;
}
