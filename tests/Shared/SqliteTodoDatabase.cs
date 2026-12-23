using System.Data;
using Microsoft.Data.Sqlite;

namespace GHLearning.UnitOfWorkSample.TestShared;

/// <summary>
/// In-memory SQLite database that stands in for MySQL, so tests run the real SQL and real transactions
/// without connecting to any service. It is attached as <c>sample</c> because the SQL targets <c>sample.todo</c>.
/// </summary>
internal sealed class SqliteTodoDatabase : IMySqlConnectionFactory, IDisposable
{
	private readonly string _attachSql = $"ATTACH DATABASE 'file:{Guid.NewGuid():N}?mode=memory&cache=shared' AS sample;";

	// The shared in-memory database lives as long as at least one connection stays open.
	private readonly SqliteConnection _keepAlive;

	public SqliteTodoDatabase()
	{
		_keepAlive = OpenConnection();
		Execute(
			"""
			CREATE TABLE sample.todo
			(
			    id          INTEGER PRIMARY KEY AUTOINCREMENT,
			    title       TEXT NOT NULL,
			    description TEXT NOT NULL,
			    created_at  TEXT NOT NULL,
			    updated_at  TEXT NOT NULL
			);
			""");
	}

	public IDbConnection Connection => OpenConnection();

	public void Insert(string title, string description, string timestamp)
		=> Execute($"INSERT INTO sample.todo (title, description, created_at, updated_at) VALUES ('{title}', '{description}', '{timestamp}', '{timestamp}');");

	/// <summary>Reads committed titles through a connection that is independent of the unit of work.</summary>
	public string[] ReadTitles()
	{
		using var command = _keepAlive.CreateCommand();
		command.CommandText = "SELECT title FROM sample.todo ORDER BY id;";
		using var reader = command.ExecuteReader();
		var titles = new List<string>();
		while (reader.Read())
		{
			titles.Add(reader.GetString(0));
		}

		return [.. titles];
	}

	public void Dispose() => _keepAlive.Dispose();

	private SqliteConnection OpenConnection()
	{
		var connection = new SqliteConnection("Data Source=:memory:;Pooling=False");
		connection.Open();
		using var command = connection.CreateCommand();
		command.CommandText = _attachSql;
		command.ExecuteNonQuery();
		return connection;
	}

	private void Execute(string sql)
	{
		using var command = _keepAlive.CreateCommand();
		command.CommandText = sql;
		command.ExecuteNonQuery();
	}
}
