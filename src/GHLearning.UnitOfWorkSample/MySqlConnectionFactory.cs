using Microsoft.Extensions.Options;
using MySqlConnector;
using System.Data;

namespace GHLearning.UnitOfWorkSample;

internal sealed class MySqlConnectionFactory(
	IOptions<MySqlConnectionOptions> options) : IMySqlConnectionFactory
{
	public IDbConnection Connection => new MySqlConnection(options.Value.ConnectionString);
}