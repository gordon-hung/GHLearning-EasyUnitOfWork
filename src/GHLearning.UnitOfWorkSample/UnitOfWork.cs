using System.Data;
using System.Data.Common;

namespace GHLearning.UnitOfWorkSample;

internal sealed class UnitOfWork(IMySqlConnectionFactory mySqlConnectionFactory) : IUnitOfWork
{
	private IDbConnection? _connection;
	private bool _disposed;

	public IDbConnection Connection
	{
		get
		{
			ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
			if (_connection == null)
			{
				_connection = mySqlConnectionFactory.Connection;
				if (_connection.State != ConnectionState.Open)
				{
					_connection.Open();
				}
			}

			return _connection;
		}
	}

	public IDbTransaction? Transaction { get; private set; }

	public void BeginTransaction()
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		if (Transaction != null)
			throw new InvalidOperationException("Transaction already started.");
		Transaction = Connection.BeginTransaction();
	}

	public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		if (Transaction != null)
		{
			throw new InvalidOperationException("Transaction already started.");
		}

		if (Connection is DbConnection dbConnection)
		{
			Transaction = await dbConnection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
		}
		else
		{
			BeginTransaction();
		}
	}

	public void Commit()
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		Transaction?.Commit();
		Transaction?.Dispose();
		Transaction = null;
	}

	public async Task CommitAsync(CancellationToken cancellationToken = default)
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		if (Transaction is DbTransaction dbTransaction)
		{
			await dbTransaction.CommitAsync(cancellationToken).ConfigureAwait(false);
			await dbTransaction.DisposeAsync().ConfigureAwait(false);
		}
		else
		{
			Commit();
		}

		Transaction = null;
	}

	public void Rollback()
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		Transaction?.Rollback();
		Transaction?.Dispose();
		Transaction = null;
	}

	public async Task RollbackAsync(CancellationToken cancellationToken = default)
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(UnitOfWork));
		if (Transaction is DbTransaction dbTransaction)
		{
			await dbTransaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
			await dbTransaction.DisposeAsync().ConfigureAwait(false);
		}
		else
		{
			Rollback();
		}

		Transaction = null;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		Transaction?.Dispose();
		_connection?.Dispose();
		_disposed = true;
		GC.SuppressFinalize(this);
	}
}
