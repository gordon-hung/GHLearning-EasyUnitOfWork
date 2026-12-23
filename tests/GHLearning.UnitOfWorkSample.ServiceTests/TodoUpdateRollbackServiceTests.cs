using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Dtos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Params;
using GHLearning.UnitOfWorkSample.Services.Todos.UpdateRollback;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace GHLearning.UnitOfWorkSample.ServiceTests;

public class TodoUpdateRollbackServiceTests
{
	private static readonly DateTimeOffset _now = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

	private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
	private readonly ITodoRepository _repository = Substitute.For<ITodoRepository>();
	private readonly TodoUpdateRollbackService _service;

	public TodoUpdateRollbackServiceTests()
		=> _service = new TodoUpdateRollbackService(NullLogger<TodoUpdateRollbackService>.Instance, _unitOfWork, _repository);

	[Fact]
	public async Task CommandAsync_AlwaysRollsBackAfterUpdate()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new TodoDto(1, "舊標題", "舊描述", _now, _now));

		await Assert.ThrowsAsync<ArgumentNullException>(
			() => _service.CommandAsync(new TodoUpdateRollbackRequest(1, "新標題", "新描述")).AsTask());

		Received.InOrder(() =>
		{
			_unitOfWork.BeginTransactionAsync(Arg.Any<CancellationToken>());
			_repository.UpdateAsync(new TodoUpdateParam(1, "新標題", "新描述"), Arg.Any<CancellationToken>());
			_unitOfWork.RollbackAsync(Arg.Any<CancellationToken>());
		});
		await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CommandAsync_DoesNotStartTransaction_WhenTodoDoesNotExist()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((TodoDto?)null);

		await Assert.ThrowsAsync<ArgumentNullException>(
			() => _service.CommandAsync(new TodoUpdateRollbackRequest(1, "新標題", "新描述")).AsTask());

		await _unitOfWork.DidNotReceive().BeginTransactionAsync(Arg.Any<CancellationToken>());
	}
}
