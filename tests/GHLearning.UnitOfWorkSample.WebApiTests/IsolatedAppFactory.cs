using GHLearning.UnitOfWorkSample.TestShared;
using GHLearning.UnitOfWorkSample.WebApi.Controllers.Todos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GHLearning.UnitOfWorkSample.WebApiTests;

/// <summary>Starts the real application with MySQL replaced by an in-memory database, so no service is contacted.</summary>
public sealed class IsolatedAppFactory : WebApplicationFactory<TodosController>
{
	internal SqliteTodoDatabase Database { get; } = new();

	/// <summary>Result reported by the replaced MySQL health check.</summary>
	public HealthStatus MySqlStatus { get; set; } = HealthStatus.Healthy;

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment("Development");
		// Safety net: anything that still tries to connect fails instead of reaching a local MySQL.
		builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=isolated.invalid;Database=sample;Connection Timeout=1");
		builder.ConfigureTestServices(services =>
		{
			services.Replace(ServiceDescriptor.Singleton<IMySqlConnectionFactory>(Database));
			services.PostConfigure<HealthCheckServiceOptions>(options =>
				options.Registrations.Single(registration => registration.Name == "MySql").Factory = _ => new StubHealthCheck(this));
		});
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			Database.Dispose();
		}
	}

	private sealed class StubHealthCheck(IsolatedAppFactory factory) : IHealthCheck
	{
		public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
			=> Task.FromResult(new HealthCheckResult(factory.MySqlStatus));
	}
}
