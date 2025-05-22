namespace Simpleverse.Repository.Entity
{
	/// <summary>
	/// Extends the <see cref="IEntity{TProjection, TUpdate, TFilter, TOptions}"/> interface
	/// to work with projected entities. It signifies that the repository operations are performed
	/// using a projection type <typeparamref name="TProjection"/> which wraps an underlying <typeparamref name="TModel"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The underlying model type. Must be a class with a parameterless constructor.</typeparam>
	/// <typeparam name="TUpdate">The type used for update operations.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering operations.</typeparam>
	/// <typeparam name="TOptions">The type used for query options.</typeparam>
	public interface IProjectedEntity<TProjection, TModel, TUpdate, TFilter, TOptions>
		: IEntity<TProjection, TUpdate, TFilter, TOptions> // Operations are on TProjection
		where TProjection : class, IProject<TModel> // TProjection wraps TModel
		where TModel : class, new()
		where TFilter : class
		where TUpdate : class
		where TOptions : class, new()
	{
	}

	/// <summary>
	/// A specialized version of <see cref="IProjectedEntity{TProjection, TModel, TUpdate, TFilter, TOptions}"/>
	/// where the update model type (<typeparamref name="TUpdate"/>) is the same as the underlying model type (<typeparamref name="TModel"/>).
	/// </summary>
	/// <typeparam name="TProjection">The projection type, implementing <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The underlying model type (also used for updates).</typeparam>
	/// <typeparam name="TFilter">The type used for filtering operations.</typeparam>
	/// <typeparam name="TOptions">The type used for query options.</typeparam>
	public interface IProjectedEntity<TProjection, TModel, TFilter, TOptions>
		: IProjectedEntity<TProjection, TModel, TModel, TFilter, TOptions> // TUpdate is TModel
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
		where TFilter : class
		where TOptions : class, new()
	{
	}

	/// <summary>
	/// A specialized version of <see cref="IProjectedEntity{TProjection, TModel, TFilter, TOptions}"/>
	/// where the filter type (<typeparamref name="TFilter"/>) is the same as the underlying model type (<typeparamref name="TModel"/>),
	/// and the update type is also <typeparamref name="TModel"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type, implementing <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The underlying model type (also used for updates and filters).</typeparam>
	/// <typeparam name="TOptions">The type used for query options.</typeparam>
	public interface IProjectedEntity<TProjection, TModel, TOptions>
		: IProjectedEntity<TProjection, TModel, TModel, TOptions> // TFilter is TModel (implicitly, as TModel is passed for TFilter generic arg in base)
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
		where TOptions : class, new()
	{
	}

	/// <summary>
	/// A specialized version of <see cref="IProjectedEntity{TProjection, TModel, TOptions}"/>
	/// using default <see cref="QueryOptions"/> for query options.
	/// The update and filter types are the same as the underlying model type (<typeparamref name="TModel"/>).
	/// </summary>
	/// <typeparam name="TProjection">The projection type, implementing <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The underlying model type (also used for updates and filters).</typeparam>
	public interface IProjectedEntity<TProjection, TModel>
		: IProjectedEntity<TProjection, TModel, QueryOptions> // TOptions is QueryOptions
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
	{
	}
}
