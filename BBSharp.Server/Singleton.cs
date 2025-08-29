using BBSharp.Server.DatabaseInterfaces;

namespace BBSharp.Server;

public static class Singleton
{
    public static IDatabaseInterface? Database { get; set; } 
}