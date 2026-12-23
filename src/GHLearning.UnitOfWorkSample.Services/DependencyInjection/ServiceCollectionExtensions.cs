using GHLearning.UnitOfWorkSample.Services.Todos.Add;
using GHLearning.UnitOfWorkSample.Services.Todos.GetById;
using GHLearning.UnitOfWorkSample.Services.Todos.Query;
using GHLearning.UnitOfWorkSample.Services.Todos.Update;
using GHLearning.UnitOfWorkSample.Services.Todos.UpdateRollback;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.UnitOfWorkSample.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddEasyUnitOfWorkServices(this IServiceCollection services)
	=> services.AddTransient<ITodoAddService, TodoAddService>()
		.AddTransient<ITodoGetByIdService, TodoGetByIdService>()
		.AddTransient<ITodoQueryService, TodoQueryService>()
		.AddTransient<ITodoUpdateService, TodoUpdateService>()
		.AddTransient<ITodoUpdateRollbackService, TodoUpdateRollbackService>();
}
