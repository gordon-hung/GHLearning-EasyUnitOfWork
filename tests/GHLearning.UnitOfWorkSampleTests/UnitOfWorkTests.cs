using System.Data;
using GHLearning.UnitOfWorkSample;
using NSubstitute;

namespace GHLearning.UnitOfWorkSampleTests;

public class UnitOfWorkTests
{
	[Fact]
	public void ShouldThrowObjectDisposedExceptionWhenAccessConnectionAfterDispose()
	{
		// Arrange
		var factory = Substitute.For<IMySqlConnectionFactory>();
		var uow = new UnitOfWork(factory);
		uow.Dispose();

		// Act & Assert
		Assert.Throws<ObjectDisposedException>(() => { var _ = uow.Connection; });
	}

	[Fact]
	public void ShouldThrowInvalidOperationExceptionWhenBeginTransactionTwice()
	{
		// Arrange
		var dbConnection = Substitute.For<IDbConnection>();
		dbConnection.State.Returns(ConnectionState.Open);
		var factory = Substitute.For<IMySqlConnectionFactory>();
		factory.Connection.Returns(dbConnection);

		var uow = new UnitOfWork(factory);
		uow.BeginTransaction();

		// Act & Assert
		Assert.Throws<InvalidOperationException>(() => uow.BeginTransaction());
	}

	[Fact]
	public void ShouldCommitAndDisposeTransactionWhenCommitCalled()
	{
		// Arrange
		var dbConnection = Substitute.For<IDbConnection>();
		dbConnection.State.Returns(ConnectionState.Open);
		var dbTransaction = Substitute.For<IDbTransaction>();
		dbConnection.BeginTransaction().Returns(dbTransaction);

		var factory = Substitute.For<IMySqlConnectionFactory>();
		factory.Connection.Returns(dbConnection);

		var uow = new UnitOfWork(factory);
		uow.BeginTransaction();

		// Act
		uow.Commit();

		// Assert
		dbTransaction.Received(1).Commit();
		dbTransaction.Received(1).Dispose();
		Assert.Null(uow.Transaction);
	}
}
