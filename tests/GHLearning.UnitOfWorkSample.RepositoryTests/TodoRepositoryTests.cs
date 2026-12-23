using System.Data;
using GHLearning.UnitOfWorkSample.Repositories.DependencyInjection;
using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Params;
using GHLearning.UnitOfWorkSample.TestShared;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.UnitOfWorkSample.RepositoryTests;

public sealed class TodoRepositoryTests : IDisposable
{
	private static readonly DateTimeOffset _createdAt = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
	private static readonly DateTimeOffset _now = new(2026, 5, 6, 7, 8, 9, TimeSpan.Zero);

	private readonly SqliteTodoDatabase _database = new();
	private readonly ServiceProvider _provider;
	private readonly ITodoRepository _repository;

	public TodoRepositoryTests()
	{
		var timeProvider = Substitute.For<TimeProvider>();
		timeProvider.GetUtcNow().Returns(_now);

		var connection = _database.Connection;
		var unitOfWork = Substitute.For<IUnitOfWork>();
		unitOfWork.Connection.Returns(connection);
		unitOfWork.Transaction.Returns((IDbTransaction?)null);

		_provider = new ServiceCollection()
			.AddSingleton(timeProvider)
			.AddSingleton(connection)
			.AddSingleton(unitOfWork)
			.AddEasyUnitOfWorkRepositories()
			.BuildServiceProvider();
		_repository = _provider.GetRequiredService<ITodoRepository>();
	}

	public void Dispose()
	{
		_provider.GetRequiredService<IUnitOfWork>().Connection.Dispose();
		_provider.Dispose();
		_database.Dispose();
	}

	[Fact]
	public async Task AddAsync_StoresTodoWithCurrentUtcTime()
	{
		await _repository.AddAsync(new TodoAddParam("標題", "描述"));

		var todo = Assert.Single(await _repository.GetAllAsync().ToListAsync());
		Assert.Equal("標題", todo.Title);
		Assert.Equal("描述", todo.Description);
		Assert.Equal(_now, todo.CreatedAt);
		Assert.Equal(_now, todo.UpdatedAt);
	}

	[Fact]
	public async Task AddAsync_TreatsSqlInValuesAsPlainText()
	{
		const string title = "'); DELETE FROM sample.todo; --";

		await _repository.AddAsync(new TodoAddParam(title, "描述"));

		Assert.Equal([title], _database.ReadTitles());
	}

	[Fact]
	public async Task GetAllAsync_ReturnsEmpty_WhenTableIsEmpty()
		=> Assert.Empty(await _repository.GetAllAsync().ToListAsync());

	[Fact]
	public async Task GetByIdAsync_MapsEveryColumn()
	{
		_database.Insert("A", "a", "2025-01-01 00:00:00");
		_database.Insert("B", "b", "2026-01-02 03:04:05");

		var todo = await _repository.GetByIdAsync(2);

		Assert.NotNull(todo);
		Assert.Equal(2, todo.Id);
		Assert.Equal("B", todo.Title);
		Assert.Equal("b", todo.Description);
		Assert.Equal(_createdAt, todo.CreatedAt);
		Assert.Equal(_createdAt, todo.UpdatedAt);
	}

	[Fact]
	public async Task GetByIdAsync_ReturnsNull_WhenIdDoesNotExist()
		=> Assert.Null(await _repository.GetByIdAsync(99));

	[Fact]
	public async Task UpdateAsync_ChangesOnlyTheGivenTodoAndKeepsCreatedAt()
	{
		_database.Insert("A", "a", "2026-01-02 03:04:05");
		_database.Insert("B", "b", "2026-01-02 03:04:05");

		await _repository.UpdateAsync(new TodoUpdateParam(1, "新標題", "新描述"));

		var updated = await _repository.GetByIdAsync(1);
		Assert.NotNull(updated);
		Assert.Equal("新標題", updated.Title);
		Assert.Equal("新描述", updated.Description);
		Assert.Equal(_createdAt, updated.CreatedAt);
		Assert.Equal(_now, updated.UpdatedAt);

		var untouched = await _repository.GetByIdAsync(2);
		Assert.NotNull(untouched);
		Assert.Equal("B", untouched.Title);
		Assert.Equal(_createdAt, untouched.UpdatedAt);
	}
}
