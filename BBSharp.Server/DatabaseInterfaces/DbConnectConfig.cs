namespace BBSharp.Server.DatabaseInterfaces;

public class DbConnectConfig
{
    public required string Host { get; set; }
    public required string User { get; set;  }
    public required string Password { get; set;  }
    public required string DatabaseName { get; set;  }
}