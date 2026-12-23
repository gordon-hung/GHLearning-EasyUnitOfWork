using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Dtos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Params;
using GHLearning.UnitOfWorkSample.Services.Todos.Update;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace GHLearning.UnitOfWorkSample.ServiceTests;

public class TodoUpdateServiceTests
{
	private static readonly DateTimeOffset _now = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

	private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
	private readonly ITodoRepository _repository = Substitute.For<ITodoRepository>();
	private readonly TodoUpdateService _service;

	public TodoUpdateServiceTests()
		=> _service = new TodoUpdateService(NullLogger<TodoUpdateService>.Instance, _unitOfWork, _repository);

	[Fact]
	public async Task CommandAsync_UpdatesInsideTransactionAndReturnsStoredTodo()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(
			new TodoDto(1, "舊標題", "舊描述", _now, _now),
			new TodoDto(1, "新標題", "新描述", _now, _now.AddHours(1)));

		var response = await _service.CommandAsync(new TodoUpdateRequest(1, "新標題", "新描述"));

		Assert.Equal(new TodoUpdateResponse(1, "新標題", "新描述", _now, _now.AddHours(1)), response);
		Received.InOrder(() =>
		{
			_unitOfWork.BeginTransactionAsync(Arg.Any<CancellationToken>());
			_repository.UpdateAsync(new TodoUpdateParam(1, "新標題", "新描述"), Arg.Any<CancellationToken>());
			_unitOfWork.CommitAsync(Arg.Any<CancellationToken>());
		});
		await _unitOfWork.DidNotReceive().RollbackAsync(Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CommandAsync_DoesNotStartTransaction_WhenTodoDoesNotExist()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((TodoDto?)null);

		await Assert.ThrowsAsync<ArgumentNullException>(
			() => _service.CommandAsync(new TodoUpdateRequest(1, "新標題", "新描述")).AsTask());

		await _unitOfWork.DidNotReceive().BeginTransactionAsync(Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CommandAsync_RollsBack_WhenTodoDisappearsDuringUpdate()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(
			new TodoDto(1, "舊標題", "舊描述", _now, _now),
			(TodoDto?)null);

		await Assert.ThrowsAsync<ArgumentNullException>(
			() => _service.CommandAsync(new TodoUpdateRequest(1, "新標題", "新描述")).AsTask());

		await _unitOfWork.Received(1).RollbackAsync(Arg.Any<CancellationToken>());
		await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CommandAsync_RollsBackAndRethrows_WhenCommitFails()
	{
		_repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new TodoDto(1, "舊標題", "舊描述", _now, _now));
		_unitOfWork.CommitAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("fail"));

		await Assert.ThrowsAsync<InvalidOperationException>(
			() => _service.CommandAsync(new TodoUpdateRequest(1, "新標題", "新描述")).AsTask());

		await _unitOfWork.Received(1).RollbackAsync(Arg.Any<CancellationToken>());
	}
}
