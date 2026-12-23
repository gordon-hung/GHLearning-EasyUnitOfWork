using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Params;
using GHLearning.UnitOfWorkSample.Services.Todos.Add;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace GHLearning.UnitOfWorkSample.ServiceTests;

public class TodoAddServiceTests
{
	[Fact]
	public async Task CommandAsync_Should_Add_And_Commit_When_Success()
	{
		// Arrange
		var logger = NullLogger<TodoAddService>.Instance;
		var uow = Substitute.For<IUnitOfWork>();
		var repo = Substitute.For<ITodoRepository>();
		var service = new TodoAddService(logger, uow, repo);

		var request = new TodoAddRequest("標題", "描述");

		// Act
		await service.CommandAsync(request);

		// Assert
		await uow.Received(1).BeginTransactionAsync(Arg.Any<CancellationToken>());
		await repo.Received(1).AddAsync(
			Arg.Is<TodoAddParam>(p => p.Title == "標題" && p.Description == "描述"),
			Arg.Any<CancellationToken>());
		await uow.Received(1).CommitAsync(Arg.Any<CancellationToken>());
		await uow.DidNotReceive().RollbackAsync(Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CommandAsync_Should_Rollback_And_Log_When_Exception()
	{
		// Arrange
		var logger = NullLogger<TodoAddService>.Instance;
		var uow = Substitute.For<IUnitOfWork>();
		var repo = Substitute.For<ITodoRepository>();
		var service = new TodoAddService(logger, uow, repo);

		var request = new TodoAddRequest("標題", "描述");
		repo.AddAsync(Arg.Any<TodoAddParam>(), Arg.Any<CancellationToken>())
			.Returns(_ => throw new InvalidOperationException("fail")); // 使用 lambda 傳回 ValueTask 例外

		// Act & Assert
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.CommandAsync(request).AsTask());

		await uow.Received(1).BeginTransactionAsync(Arg.Any<CancellationToken>());
		await repo.Received(1).AddAsync(Arg.Any<TodoAddParam>(), Arg.Any<CancellationToken>());
		await uow.Received(1).RollbackAsync(Arg.Any<CancellationToken>());
		await uow.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
	}
}