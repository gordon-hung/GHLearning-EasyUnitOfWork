namespace GHLearning.UnitOfWorkSample;

public record MySqlConnectionOptions
{
    public string ConnectionString { get; set; } = default!;
}
