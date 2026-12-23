using System.Data;
using GHLearning.UnitOfWorkSample;
using GHLearning.UnitOfWorkSample.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.UnitOfWorkSampleTests;

public class ServiceCollectionExtensionsTests
{
	[Fact]
	public void AddEasyUnitOfWork_CreatesNewClosedConnectionFromOptions()
	{
		using var provider = CreateProvider();
		var factory = provider.GetRequiredService<IMySqlConnectionFactory>();

		// Creating the connection object does not connect to the server.
		using var first = factory.Connection;
		using var second = factory.Connection;

		Assert.NotSame(first, second);
		Assert.Equal(ConnectionState.Closed, first.State);
		Assert.Equal("isolated.invalid", new MySqlConnector.MySqlConnectionStringBuilder(first.ConnectionString).Server);
	}

	[Fact]
	public void AddEasyUnitOfWork_SharesUnitOfWorkWithinScopeOnly()
	{
		using var provider = CreateProvider();
		using var scope = provider.CreateScope();
		using var otherScope = provider.CreateScope();

		var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

		Assert.Same(unitOfWork, scope.ServiceProvider.GetRequiredService<IUnitOfWork>());
		Assert.NotSame(unitOfWork, otherScope.ServiceProvider.GetRequiredService<IUnitOfWork>());
	}

	private static ServiceProvider CreateProvider()
		=> new ServiceCollection()
			.AddEasyUnitOfWork((options, _) => options.ConnectionString = "Server=isolated.invalid;Database=sample")
			.BuildServiceProvider();
}
