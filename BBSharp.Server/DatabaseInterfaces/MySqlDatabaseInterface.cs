using System.Data.Common;
using MySql.Data.MySqlClient;

namespace BBSharp.Server.DatabaseInterfaces;

public class MySqlDatabaseInterface : IDatabaseInterface
{
    public DbConnection DbConnection { get; }

    public MySqlDatabaseInterface(DbConnectConfig dbConnectConfig)
    {
        var dbString = new DbConnectionStringBuilder();
        dbString["server"] = dbConnectConfig.Host;
        dbString["uid"] = dbConnectConfig.User; 
        dbString["pwd"] = dbConnectConfig.Password;
        DbConnection = new MySqlConnection(dbString.ConnectionString); 
    }
    public IEnumerable<object?> Select(params string[] columns)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<object?> SelectWhere(string[] conditions, params string[] columns)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<object?> Query(string query)
    {
        throw new NotImplementedException();
    }
}