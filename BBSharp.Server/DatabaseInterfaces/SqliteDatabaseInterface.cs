using System.Data.Common;

namespace BBSharp.Server.DatabaseInterfaces;

public class SqliteDatabaseInterface : IDatabaseInterface
{
    public DbConnection DbConnection { get; }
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