using System.Net;
using System.Net.Http.Json;
using GHLearning.UnitOfWorkSample.Services.Todos.GetById;
using GHLearning.UnitOfWorkSample.Services.Todos.Query;
using GHLearning.UnitOfWorkSample.Services.Todos.Update;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GHLearning.UnitOfWorkSample.WebApiTests;

public sealed class TodosApiTests : IDisposable
{
	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public TodosApiTests() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Fact]
	public async Task Add_CommitsTodoThatCanBeReadBack()
	{
		var before = DateTimeOffset.UtcNow.AddSeconds(-1);

		var response = await _client.PostAsJsonAsync("/api/todos/add", new { title = "標題", description = "描述" });

		Assert.True(response.IsSuccessStatusCode);
		var todo = await _client.GetFromJsonAsync<TodoGetByIdResponse>("/api/todos/1");
		Assert.NotNull(todo);
		Assert.Equal("標題", todo.Title);
		Assert.Equal("描述", todo.Description);
		Assert.InRange(todo.CreatedAt, before, DateTimeOffset.UtcNow.AddSeconds(1));
	}

	[Fact]
	public async Task Add_ReturnsBadRequest_WhenTitleIsMissing()
	{
		var response = await _client.PostAsJsonAsync("/api/todos/add", new { description = "描述" });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Empty(_factory.Database.ReadTitles());
	}

	[Fact]
	public async Task GetById_ReturnsNoContent_WhenTodoDoesNotExist()
	{
		var response = await _client.GetAsync("/api/todos/99");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	[Fact]
	public async Task Update_CommitsNewValues()
	{
		_factory.Database.Insert("舊標題", "舊描述", "2026-01-02 03:04:05");

		var response = await _client.PatchAsJsonAsync("/api/todos/1", new { title = "新標題", description = "新描述" });

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var todo = await response.Content.ReadFromJsonAsync<TodoUpdateResponse>();
		Assert.NotNull(todo);
		Assert.Equal("新標題", todo.Title);
		Assert.True(todo.UpdatedAt > todo.CreatedAt);
		Assert.Equal(["新標題"], _factory.Database.ReadTitles());
	}

	[Fact]
	public async Task UpdateRollback_FailsAndLeavesTodoUnchanged()
	{
		_factory.Database.Insert("舊標題", "舊描述", "2026-01-02 03:04:05");

		var response = await _client.PatchAsJsonAsync("/api/todos/1/rollback", new { title = "新標題", description = "新描述" });

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.Equal(["舊標題"], _factory.Database.ReadTitles());
	}

	[Theory]
	[InlineData("/api/todos/99")]
	[InlineData("/api/todos/99/rollback")]
	public async Task Update_ReturnsNotFound_WhenTodoDoesNotExist(string path)
	{
		_factory.Database.Insert("舊標題", "舊描述", "2026-01-02 03:04:05");

		var response = await _client.PatchAsJsonAsync(path, new { title = "新標題", description = "新描述" });

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		Assert.Equal(["舊標題"], _factory.Database.ReadTitles());
	}

	[Fact]
	public async Task QueryService_ReturnsAllTodos()
	{
		_factory.Database.Insert("A", "a", "2026-01-02 03:04:05");
		_factory.Database.Insert("B", "b", "2026-01-02 03:04:05");
		await using var scope = _factory.Services.CreateAsyncScope();

		var todos = await scope.ServiceProvider.GetRequiredService<ITodoQueryService>()
			.QueryAsync(new TodoQueryRequest())
			.ToListAsync();

		Assert.Equal(["A", "B"], todos.Select(todo => todo.Title));
	}

	[Theory]
	[InlineData("/live", HealthStatus.Unhealthy, HttpStatusCode.OK)]
	[InlineData("/healthz", HealthStatus.Healthy, HttpStatusCode.OK)]
	[InlineData("/healthz", HealthStatus.Unhealthy, HttpStatusCode.ServiceUnavailable)]
	public async Task HealthEndpoints_ReflectMySqlOnlyOnHealthz(string path, HealthStatus mySqlStatus, HttpStatusCode expected)
	{
		_factory.MySqlStatus = mySqlStatus;

		var response = await _client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}

	[Theory]
	[InlineData("/openapi/v1.json")]
	[InlineData("/swagger/index.html")]
	[InlineData("/api-docs/index.html")]
	[InlineData("/scalar/v1")]
	public async Task DocumentationPages_AreAvailableInDevelopment(string path)
	{
		var response = await _client.GetAsync(path);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}
}
