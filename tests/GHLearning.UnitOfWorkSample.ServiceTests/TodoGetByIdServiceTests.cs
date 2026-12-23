using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Dtos;
using GHLearning.UnitOfWorkSample.Services.Todos.GetById;
using NSubstitute;

namespace GHLearning.UnitOfWorkSample.ServiceTests;

public class TodoGetByIdServiceTests
{
	[Fact]
	public async Task GetAsync_Should_Return_Response_When_Found()
	{
		// Arrange
		var repo = Substitute.For<ITodoRepository>();
		var service = new TodoGetByIdService(repo);
		var now = DateTime.UtcNow;
		var dto = new TodoDto(1, "標題", "描述", now, now);
		repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(dto);

		var request = new TodoGetByIdRequest(1);

		// Act
		var result = await service.GetAsync(request);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(1, result.Id);
		Assert.Equal("標題", result.Title);
		Assert.Equal("描述", result.Description);
		Assert.Equal(now, result.CreatedAt);
		Assert.Equal(now, result.UpdatedAt);
	}

	[Fact]
	public async Task GetAsync_Should_Return_Null_When_Not_Found()
	{
		// Arrange
		var repo = Substitute.For<ITodoRepository>();
		var service = new TodoGetByIdService(repo);
		repo.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns((TodoDto?)null);

		var request = new TodoGetByIdRequest(2);

		// Act
		var result = await service.GetAsync(request);

		// Assert
		Assert.Null(result);
	}
}