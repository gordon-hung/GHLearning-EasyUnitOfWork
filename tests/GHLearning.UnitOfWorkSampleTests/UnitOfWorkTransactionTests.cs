using System.Data;
using GHLearning.UnitOfWorkSample;
using GHLearning.UnitOfWorkSample.TestShared;
using NSubstitute;

namespace GHLearning.UnitOfWorkSampleTests;

/// <summary>Runs the unit of work on real (in-memory) transactions and on plain <see cref="IDbConnection"/> implementations.</summary>
public sealed class UnitOfWorkTransactionTests : IDisposable
{
	private readonly SqliteTodoDatabase _database = new();

	public void Dispose() => _database.Dispose();

	[Fact]
	public async Task CommitAsync_KeepsChangesAndClearsTransaction()
	{
		using var unitOfWork = new UnitOfWork(_database);
		await unitOfWork.BeginTransactionAsync();
		Insert(unitOfWork, "A");

		await unitOfWork.CommitAsync();

		Assert.Null(unitOfWork.Transaction);
		Assert.Equal(["A"], _database.ReadTitles());
	}

	[Fact]
	public async Task RollbackAsync_DiscardsChangesAndClearsTransaction()
	{
		using var unitOfWork = new UnitOfWork(_database);
		await unitOfWork.BeginTransactionAsync();
		Insert(unitOfWork, "A");

		await unitOfWork.RollbackAsync();

		Assert.Null(unitOfWork.Transaction);
		Assert.Empty(_database.ReadTitles());
	}

	[Fact]
	public void Rollback_DiscardsChangesAndClearsTransaction()
	{
		using var unitOfWork = new UnitOfWork(_database);
		unitOfWork.BeginTransaction();
		Insert(unitOfWork, "A");

		unitOfWork.Rollback();

		Assert.Null(unitOfWork.Transaction);
		Assert.Empty(_database.ReadTitles());
	}

	[Fact]
	public void Dispose_DiscardsUncommittedChanges()
	{
		var unitOfWork = new UnitOfWork(_database);
		unitOfWork.BeginTransaction();
		Insert(unitOfWork, "A");

		unitOfWork.Dispose();
		unitOfWork.Dispose();

		Assert.Empty(_database.ReadTitles());
	}

	[Fact]
	public async Task BeginTransactionAsync_CanStartAgainAfterCommit()
	{
		using var unitOfWork = new UnitOfWork(_database);
		await unitOfWork.BeginTransactionAsync();
		Insert(unitOfWork, "A");
		await unitOfWork.CommitAsync();

		await unitOfWork.BeginTransactionAsync();
		Insert(unitOfWork, "B");
		await unitOfWork.RollbackAsync();

		Assert.Equal(["A"], _database.ReadTitles());
	}

	[Fact]
	public async Task BeginTransactionAsync_Throws_WhenTransactionAlreadyStarted()
	{
		using var unitOfWork = new UnitOfWork(_database);
		await unitOfWork.BeginTransactionAsync();

		await Assert.ThrowsAsync<InvalidOperationException>(() => unitOfWork.BeginTransactionAsync());
	}

	[Fact]
	public void Connection_OpensClosedConnectionOnlyOnce()
	{
		var connection = Substitute.For<IDbConnection>();
		connection.State.Returns(ConnectionState.Closed);
		var factory = Substitute.For<IMySqlConnectionFactory>();
		factory.Connection.Returns(connection);
		using var unitOfWork = new UnitOfWork(factory);

		Assert.Same(connection, unitOfWork.Connection);
		Assert.Same(connection, unitOfWork.Connection);

		connection.Received(1).Open();
	}

	[Fact]
	public async Task AsyncMethods_FallBackToSyncCalls_WhenConnectionIsNotDbConnection()
	{
		var transaction = Substitute.For<IDbTransaction>();
		var connection = Substitute.For<IDbConnection>();
		connection.State.Returns(ConnectionState.Open);
		connection.BeginTransaction().Returns(transaction);
		var factory = Substitute.For<IMySqlConnectionFactory>();
		factory.Connection.Returns(connection);
		using var unitOfWork = new UnitOfWork(factory);

		await unitOfWork.BeginTransactionAsync();
		Assert.Same(transaction, unitOfWork.Transaction);
		await unitOfWork.CommitAsync();
		transaction.Received(1).Commit();

		await unitOfWork.BeginTransactionAsync();
		await unitOfWork.RollbackAsync();
		transaction.Received(1).Rollback();
		Assert.Null(unitOfWork.Transaction);
	}

	private static void Insert(UnitOfWork unitOfWork, string title)
	{
		using var command = unitOfWork.Connection.CreateCommand();
		command.Transaction = unitOfWork.Transaction;
		command.CommandText = $"INSERT INTO sample.todo (title, description, created_at, updated_at) VALUES ('{title}', '', '', '');";
		command.ExecuteNonQuery();
	}
}
