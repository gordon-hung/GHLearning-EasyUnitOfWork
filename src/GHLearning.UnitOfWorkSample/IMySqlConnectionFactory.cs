using System.Data;

namespace GHLearning.UnitOfWorkSample;

public interface IMySqlConnectionFactory
{
    public IDbConnection Connection { get; }
}
