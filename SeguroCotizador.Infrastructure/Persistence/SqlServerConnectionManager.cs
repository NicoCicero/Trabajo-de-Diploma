using System.Data;
using System.Data.SqlClient;

namespace SeguroCotizador.Infrastructure.Persistence;

public sealed class SqlServerConnectionManager
{
    private static readonly object LockObject = new();
    private static SqlServerConnectionManager? _instance;
    private readonly string _connectionString;
    private SqlServerConnectionManager(string connectionString) => _connectionString = connectionString;

    public static SqlServerConnectionManager GetInstance(string connectionString)
    {
        lock (LockObject)
        {
            _instance ??= new SqlServerConnectionManager(connectionString);
            return _instance;
        }
    }

    public SqlConnection CreateOpenConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public SqlTransaction BeginSerializableTransaction(SqlConnection connection) => connection.BeginTransaction(IsolationLevel.Serializable);
}
