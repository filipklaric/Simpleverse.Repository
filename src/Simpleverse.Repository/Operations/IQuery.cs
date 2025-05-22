namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Combines common query operations for entities into a single interface.
	/// This interface inherits from <see cref="IQueryExist{TFilter}"/>,
	/// <see cref="IQueryGet{TModel, TFilter, TOptions}"/>, and <see cref="IQueryList{TModel, TFilter, TOptions}"/>,
	/// providing a comprehensive set of read operations.
	/// </summary>
	/// <typeparam name="TModel">The type of the model entity being queried. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering query operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options (e.g., paging, sorting). Must be a class.</typeparam>
	public interface IQuery<TModel, TFilter, TOptions>
		: IQueryExist<TFilter>, IQueryGet<TModel, TFilter, TOptions>, IQueryList<TModel, TFilter, TOptions>
		where TModel : class
		where TFilter : class
		where TOptions : class
	{
	}
}
