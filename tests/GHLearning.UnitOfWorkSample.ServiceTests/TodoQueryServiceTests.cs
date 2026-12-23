using GHLearning.UnitOfWorkSample.Repositories.Todos;
using GHLearning.UnitOfWorkSample.Repositories.Todos.Dtos;
using GHLearning.UnitOfWorkSample.Services.Todos.Query;
using NSubstitute;

namespace GHLearning.UnitOfWorkSample.ServiceTests;

public class TodoQueryServiceTests
{
    [Fact]
    public async Task QueryAsync_Should_Return_List_When_Exist()
    {
        // Arrange
        var repo = Substitute.For<ITodoRepository>();
        var service = new TodoQueryService(repo);
        var now = DateTime.UtcNow;
        var todos = new List<TodoDto>
        {
            new(1, "A", "B", now, now),
            new(2, "C", "D", now, now)
        };
        repo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(todos.ToAsyncEnumerable());

        var request = new TodoQueryRequest();

        // Act
        var result = await service.QueryAsync(request).ToListAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("A", result[0].Title);
        Assert.Equal("C", result[1].Title);
    }

    [Fact]
    public async Task QueryAsync_Should_Return_Empty_When_None()
    {
        // Arrange
        var repo = Substitute.For<ITodoRepository>();
        var service = new TodoQueryService(repo);
        repo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(AsyncEnumerable.Empty<TodoDto>());

        var request = new TodoQueryRequest();

        // Act
        var result = await service.QueryAsync(request).ToListAsync();

        // Assert
        Assert.Empty(result);
    }
}
