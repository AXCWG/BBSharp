using System.Collections;
using System.Data.Common;

namespace BBSharp.Server.DatabaseInterfaces;

public interface IDatabaseInterface
{
    
    DbConnection DbConnection { get; }
    IEnumerable<object?> Select(params string[] columns);
    IEnumerable<object?> SelectWhere(string[] conditions, params string[] columns); 
    IEnumerable<object?> Query(string query);
}