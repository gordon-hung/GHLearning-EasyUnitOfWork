namespace GHLearning.UnitOfWorkSample.Repositories.Todos.Params;

public record TodoUpdateParam(
    int Id,
    string Title,
    string Description);
