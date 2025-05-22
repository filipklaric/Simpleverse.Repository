using Simpleverse.Repository.Operations;

namespace Simpleverse.Repository.Entity
{
	/// <summary>
	/// Represents a comprehensive entity repository interface that combines various CRUD (Create, Read, Update, Delete)
	/// and other data manipulation operations.
	/// </summary>
	/// <typeparam name="TModel">The type of the model object that the repository works with.</typeparam>
	/// <typeparam name="TUpdate">The type used for update operations, often a subset or specific view of <typeparamref name="TModel"/>.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering query operations.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options (e.g., paging, sorting).</typeparam>
	public interface IEntity<TModel, TUpdate, TFilter, TOptions>
		: IAdd<TModel>,
		IAggregate<TFilter>,
		IDelete<TModel, TFilter, TOptions>,
		IQuery<TModel, TFilter, TOptions>,
		IReplace<TModel, TFilter>,
		IUpdate<TUpdate, TFilter, TOptions>,
		IUpsert<TModel>
		where TModel : class
		where TUpdate : class
		where TFilter : class
		where TOptions : class, new()
	{
	}

	/// <summary>
	/// Represents an entity repository interface where the update model type (<typeparamref name="TUpdate"/>)
	/// is the same as the primary model type (<typeparamref name="TModel"/>).
	/// </summary>
	/// <typeparam name="TModel">The type of the model object that the repository works with (also used for updates).</typeparam>
	/// <typeparam name="TFilter">The type used for filtering query operations.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options.</typeparam>
	public interface IEntity<TModel, TFilter, TOptions>
		: IEntity<TModel, TModel, TFilter, TOptions>
		where TModel : class
		where TFilter : class
		where TOptions : class, new()
	{

	}

	/// <summary>
	/// Represents an entity repository interface where both the update model type (<typeparamref name="TUpdate"/>)
	/// and the filter type (<typeparamref name="TFilter"/>) are the same as the primary model type (<typeparamref name="TModel"/>).
	/// </summary>
	/// <typeparam name="TModel">The type of the model object that the repository works with (also used for updates and filters).</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options.</typeparam>
	public interface IEntity<TModel, TOptions>
		: IEntity<TModel, TModel, TOptions> // Note: This should ideally be IEntity<TModel, TModel, TModel, TOptions> if TFilter is also TModel.
											// Assuming TFilter defaults to TModel in this context or is handled by the concrete implementation.
											// For clarity, if TFilter is always TModel here, the base interface could be specified more explicitly.
											// However, following the existing structure. A common scenario might be using TModel for basic filters.
		where TModel : class
		where TOptions : class, new()
	{

	}

	/// <summary>
	/// Represents an entity repository interface with default query options (<see cref="QueryOptions"/>).
	/// Both the update model type (<typeparamref name="TUpdate"/>) and the filter type (<typeparamref name="TFilter"/>)
	/// are the same as the primary model type (<typeparamref name="TModel"/>).
	/// </summary>
	/// <typeparam name="TModel">The type of the model object that the repository works with (also used for updates and filters).</typeparam>
	public interface IEntity<TModel>
		: IEntity<TModel, QueryOptions> // This implies TFilter is TModel and TOptions is QueryOptions.
		where TModel : class
	{

	}
}
