using System.Data;

namespace OrquestradorIA.Data.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
    string ConnectionString { get; }
}
