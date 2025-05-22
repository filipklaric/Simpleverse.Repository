using Simpleverse.Repository.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Entity
{
	/// <summary>
	/// A base class for projecting entities of type <typeparamref name="TModel"/> to a projection type <typeparamref name="TProjection"/>.
	/// It wraps an underlying <typeparamref name="TEntity"/> repository and delegates operations to it, transforming data to and from the projection type.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TEntity">The type of the underlying entity repository. Must implement <see cref="IEntity{TModel, TUpdate, TFilter, TOptions}"/>.</typeparam>
	/// <typeparam name="TModel">The model type used by the underlying entity repository. Must be a class with a parameterless constructor.</typeparam>
	/// <typeparam name="TUpdate">The type used for update operations. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for query options. Must be a class with a parameterless constructor.</typeparam>
	public class ProjectedEntity<TProjection, TEntity, TModel, TUpdate, TFilter, TOptions>
		: IProjectedEntity<TProjection, TModel, TUpdate, TFilter, TOptions>
		where TProjection : class, IProject<TModel>
		where TEntity : IEntity<TModel, TUpdate, TFilter, TOptions>
		where TModel : class, new()
		where TFilter : class
		where TUpdate : class
		where TOptions : class, new()
	{
		/// <summary>
		/// Cached constructor info for <typeparamref name="TProjection"/> that takes a <typeparamref name="TModel"/> argument.
		/// Used if a custom creator function is not provided.
		/// </summary>
		protected ConstructorInfo _constructorMethod;
		/// <summary>
		/// A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.
		/// </summary>
		protected readonly Func<TModel, TProjection> _creator;
		/// <summary>
		/// The underlying entity repository.
		/// </summary>
		protected readonly TEntity _entity;

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TEntity, TModel, TUpdate, TFilter, TOptions}"/> class.
		/// </summary>
		/// <param name="entity">The underlying entity repository.</param>
		public ProjectedEntity(TEntity entity)
		{
			_entity = entity;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TEntity, TModel, TUpdate, TFilter, TOptions}"/> class with a custom creator function.
		/// </summary>
		/// <param name="entity">The underlying entity repository.</param>
		/// <param name="creator">A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.</param>
		public ProjectedEntity(TEntity entity, Func<TModel, TProjection> creator)
			: this(entity)
		{
			_creator = creator;
		}

		#region IAdd

		/// <summary>
		/// Adds a single projected entity to the repository.
		/// </summary>
		/// <param name="model">The projected entity to add.</param>
		/// <returns>The number of entities added (usually 1 or 0).</returns>
		public Task<int> AddAsync(TProjection model)
			=> AddAsync(new[] { model });

		/// <summary>
		/// Adds multiple projected entities to the repository.
		/// </summary>
		/// <param name="models">The collection of projected entities to add.</param>
		/// <returns>The total number of entities added.</returns>
		public virtual Task<int> AddAsync(IEnumerable<TProjection> models)
			=> _entity.AddAsync(models.Select(x => x.Model));

		#endregion

		#region IDelete

		/// <summary>
		/// Deletes entities from the repository based on a filter.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>The number of entities deleted.</returns>
		public virtual Task<int> DeleteAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
			=> _entity.DeleteAsync(filterSetup, optionsSetup);

		/// <summary>
		/// Deletes a single projected entity from the repository.
		/// </summary>
		/// <param name="model">The projected entity to delete.</param>
		/// <returns>True if the entity was deleted, otherwise false.</returns>
		public async Task<bool> DeleteAsync(TProjection model)
			=> await DeleteAsync(new[] { model }) > 0;

		/// <summary>
		/// Deletes multiple projected entities from the repository.
		/// </summary>
		/// <param name="models">The collection of projected entities to delete.</param>
		/// <returns>The total number of entities deleted.</returns>
		public virtual Task<int> DeleteAsync(IEnumerable<TProjection> models)
			=> _entity.DeleteAsync(models.Select(x => x.Model));

		#endregion

		#region IQuery

		/// <summary>
		/// Checks if any entity exists in the repository based on a filter.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <returns>True if at least one entity matching the filter exists, otherwise false.</returns>
		public virtual async Task<bool> ExistsAsync(Action<TFilter> filterSetup = null)
			 => await GetAsync(filterSetup, null) != null;

		#region Get

		/// <summary>
		/// Retrieves a single projected entity from the repository based on a filter.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>The projected entity if found, otherwise null.</returns>
		public async Task<TProjection> GetAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
		{
			var model = await GetAsync<TModel>(filterSetup, optionsSetup);
			if (model == null)
				return null;

			return Instance(model);
		}

		/// <summary>
		/// Retrieves a single entity of type <typeparamref name="T"/> from the repository based on a filter.
		/// </summary>
		/// <typeparam name="T">The type of the entity to retrieve.</typeparam>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>The entity of type <typeparamref name="T"/> if found, otherwise null.</returns>
		public virtual async Task<T> GetAsync<T>(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
			=> (await ListAsync<T>(filterSetup, optionsSetup)).FirstOrDefault();

		#endregion

		#region List

		/// <summary>
		/// Retrieves a list of projected entities from the repository based on a filter.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>An enumerable collection of projected entities.</returns>
		public Task<IEnumerable<TProjection>> ListAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
			=> ListAsync(GetFilter(filterSetup), optionsSetup.Get());

		/// <summary>
		/// Retrieves a list of entities of type <typeparamref name="T"/> from the repository based on a filter.
		/// </summary>
		/// <typeparam name="T">The type of the entities to retrieve.</typeparam>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>An enumerable collection of entities of type <typeparamref name="T"/>.</returns>
		public Task<IEnumerable<T>> ListAsync<T>(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
			=> ListAsync<T>(GetFilter(filterSetup), optionsSetup.Get());

		/// <summary>
		/// Retrieves a list of projected entities from the repository based on a filter and options.
		/// </summary>
		/// <param name="filter">The filter to apply.</param>
		/// <param name="options">The query options to apply.</param>
		/// <returns>An enumerable collection of projected entities.</returns>
		public virtual async Task<IEnumerable<TProjection>> ListAsync(TFilter filter, TOptions options)
		{
			var models = await _entity.ListAsync(filter, options);
			if (models == null)
				return default;

			return models.Select(Instance);
		}

		/// <summary>
		/// Retrieves a list of entities of type <typeparamref name="T"/> from the repository based on a filter and options.
		/// </summary>
		/// <typeparam name="T">The type of the entities to retrieve.</typeparam>
		/// <param name="filter">The filter to apply.</param>
		/// <param name="options">The query options to apply.</param>
		/// <returns>An enumerable collection of entities of type <typeparamref name="T"/>.</returns>
		public virtual Task<IEnumerable<T>> ListAsync<T>(TFilter filter, TOptions options)
			=> _entity.ListAsync<T>(filter, options);

		#endregion

		#endregion

		#region IAggregate

		#region Max

		/// <summary>
		/// Gets the maximum value of a specified column.
		/// </summary>
		/// <typeparam name="TResult">The type of the result (must be a struct).</typeparam>
		/// <param name="columnName">The name of the column to aggregate.</param>
		/// <returns>The maximum value, or null if no records are found or the column is all nulls.</returns>
		public Task<TResult?> MaxAsync<TResult>(string columnName) where TResult : struct
			=> MaxAsync<TResult>(columnName, null);

		/// <summary>
		/// Gets the maximum value of a specified column based on a filter.
		/// </summary>
		/// <typeparam name="TResult">The type of the result (must be a struct).</typeparam>
		/// <param name="columnName">The name of the column to aggregate.</param>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <returns>The maximum value, or null if no records are found or the column is all nulls.</returns>
		public virtual Task<TResult?> MaxAsync<TResult>(string columnName, Action<TFilter> filterSetup) where TResult : struct
			=> _entity.MaxAsync<TResult>(columnName, filterSetup);

		#endregion

		#region Min

		/// <summary>
		/// Gets the minimum value of a specified column.
		/// </summary>
		/// <typeparam name="TResult">The type of the result (must be a struct).</typeparam>
		/// <param name="columnName">The name of the column to aggregate.</param>
		/// <returns>The minimum value, or null if no records are found or the column is all nulls.</returns>
		public Task<TResult?> MinAsync<TResult>(string columnName) where TResult : struct
			=> MinAsync<TResult>(columnName, null);

		/// <summary>
		/// Gets the minimum value of a specified column based on a filter.
		/// </summary>
		/// <typeparam name="TResult">The type of the result (must be a struct).</typeparam>
		/// <param name="columnName">The name of the column to aggregate.</param>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <returns>The minimum value, or null if no records are found or the column is all nulls.</returns>
		public virtual Task<TResult?> MinAsync<TResult>(string columnName, Action<TFilter> filterSetup) where TResult : struct
			=> _entity.MinAsync<TResult>(columnName, filterSetup);

		#endregion

		#endregion

		#region IDelete

		/// <summary>
		/// Replaces entities matching a filter with a new set of projected entities.
		/// This is typically implemented as a delete operation followed by an add operation.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter for entities to be replaced.</param>
		/// <param name="models">The collection of new projected entities to add.</param>
		/// <returns>A tuple containing the number of deleted entities and the number of added entities.</returns>
		public virtual Task<(int Deleted, int Added)> ReplaceAsync(Action<TFilter> filterSetup, IEnumerable<TProjection> models)
			=> _entity.ReplaceAsync(filterSetup, models.Select(x => x.Model));

		#endregion

		#region IUpdate

		/// <summary>
		/// Updates entities in the repository based on an update specification and a filter.
		/// </summary>
		/// <param name="updateSetup">An action to configure the update specification.</param>
		/// <param name="filterSetup">An action to configure the filter for entities to be updated.</param>
		/// <param name="optionsSetup">An action to configure query options.</param>
		/// <returns>The number of entities updated.</returns>
		public virtual Task<int> UpdateAsync(Action<TUpdate> updateSetup, Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null)
			=> _entity.UpdateAsync(updateSetup, filterSetup, optionsSetup);

		/// <summary>
		/// Updates a single projected entity in the repository.
		/// </summary>
		/// <param name="model">The projected entity to update. The underlying model is used for the update operation.</param>
		/// <returns>The number of entities updated (usually 1 or 0).</returns>
		public Task<int> UpdateAsync(TProjection model)
			=> UpdateAsync(new[] { model });

		/// <summary>
		/// Updates multiple projected entities in the repository.
		/// </summary>
		/// <param name="models">The collection of projected entities to update. The underlying models are used for the update operation.</param>
		/// <returns>The total number of entities updated.</returns>
		public virtual Task<int> UpdateAsync(IEnumerable<TProjection> models)
			=> _entity.UpdateAsync(models.Select(x => x.Model));

		#endregion

		#region IUpsert

		/// <summary>
		/// Inserts a single projected entity if it does not exist, or updates it if it does.
		/// </summary>
		/// <param name="model">The projected entity to upsert.</param>
		/// <returns>The number of entities affected (e.g., 1 for insert/update, or more if the operation is complex).</returns>
		public Task<int> UpsertAsync(TProjection model)
			=> UpsertAsync(new[] { model });

		/// <summary>
		/// Inserts multiple projected entities if they do not exist, or updates them if they do.
		/// </summary>
		/// <param name="models">The collection of projected entities to upsert.</param>
		/// <returns>The total number of entities affected.</returns>
		public virtual Task<int> UpsertAsync(IEnumerable<TProjection> models)
			=> _entity.UpsertAsync(models.Select(x => x.Model));

		#endregion

		/// <summary>
		/// Creates an instance of <typeparamref name="TProjection"/> from a <typeparamref name="TModel"/> instance.
		/// Uses the provided <see cref="_creator"/> function if available, otherwise uses reflection to call a constructor
		/// of <typeparamref name="TProjection"/> that accepts a <typeparamref name="TModel"/> argument.
		/// </summary>
		/// <param name="model">The model instance to project.</param>
		/// <returns>A new instance of <typeparamref name="TProjection"/>.</returns>
		/// <exception cref="MissingMethodException">If no suitable constructor is found for <typeparamref name="TProjection"/> and no creator function is provided.</exception>
		protected TProjection Instance(TModel model)
		{
			if (_creator != null)
				return _creator(model);

			if (_constructorMethod == null)
			{
				_constructorMethod = typeof(TProjection).GetConstructor(new[] { typeof(TModel) });
				if (_constructorMethod == null)
					throw new MissingMethodException($"No constructor found for type '{typeof(TProjection).FullName}' that accepts an argument of type '{typeof(TModel).FullName}'. Consider providing a custom creator function.");
			}

			return (TProjection)_constructorMethod.Invoke(new object[] { model });
		}

		/// <summary>
		/// Gets a filter instance, creating one using <see cref="ChangeProxyFactory"/> if the setup action is null or doesn't modify it.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter.</param>
		/// <returns>A configured instance of <typeparamref name="TFilter"/>.</returns>
		protected TFilter GetFilter(Action<TFilter> filterSetup)
		{
			return filterSetup.Get(
				() => ChangeProxyFactory.Create<TFilter>()
			);
		}
	}

	/// <summary>
	/// A specialized version of <see cref="ProjectedEntity{TProjection, TEntity, TModel, TUpdate, TFilter, TOptions}"/>
	/// where the underlying entity repository type is <see cref="IEntity{TModel, TUpdate, TFilter, TOptions}"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The model type. Must be a class with a parameterless constructor.</typeparam>
	/// <typeparam name="TUpdate">The type used for update operations. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for query options. Must be a class with a parameterless constructor.</typeparam>
	public class ProjectedEntity<TProjection, TModel, TUpdate, TFilter, TOptions>
		: ProjectedEntity<TProjection, IEntity<TModel, TUpdate, TFilter, TOptions>, TModel, TUpdate, TFilter, TOptions>
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
		where TFilter : class
		where TUpdate : class
		where TOptions : class, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TUpdate, TFilter, TOptions}"/> class.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TUpdate, TFilter, TOptions}"/>.</param>
		public ProjectedEntity(IEntity<TModel, TUpdate, TFilter, TOptions> entity)
			: base(entity)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TUpdate, TFilter, TOptions}"/> class with a custom creator function.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TUpdate, TFilter, TOptions}"/>.</param>
		/// <param name="creator">A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.</param>
		public ProjectedEntity(IEntity<TModel, TUpdate, TFilter, TOptions> entity, Func<TModel, TProjection> creator)
			: base(entity, creator)
		{
		}
	}

	/// <summary>
	/// A specialized version of <see cref="ProjectedEntity{TProjection, TModel, TUpdate, TFilter, TOptions}"/>
	/// where the update type (<typeparamref name="TUpdate"/>) is the same as the model type (<typeparamref name="TModel"/>).
	/// It implements <see cref="IProjectedEntity{TProjection, TModel, TFilter, TOptions}"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The model type (also used for updates). Must be a class with a parameterless constructor.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for query options. Must be a class with a parameterless constructor.</typeparam>
	public class ProjectedEntity<TProjection, TModel, TFilter, TOptions>
		: ProjectedEntity<TProjection, TModel, TModel, TFilter, TOptions>, IProjectedEntity<TProjection, TModel, TFilter, TOptions>
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
		where TFilter : class
		where TOptions : class, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TFilter, TOptions}"/> class.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TFilter, TOptions}"/>.</param>
		public ProjectedEntity(IEntity<TModel, TFilter, TOptions> entity)
			: base(entity)
		{

		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TFilter, TOptions}"/> class with a custom creator function.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TFilter, TOptions}"/>.</param>
		/// <param name="creator">A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.</param>
		public ProjectedEntity(IEntity<TModel, TFilter, TOptions> entity, Func<TModel, TProjection> creator)
			: base(entity, creator)
		{
		}
	}

	/// <summary>
	/// A specialized version of <see cref="ProjectedEntity{TProjection, TModel, TFilter, TOptions}"/>
	/// where the filter type (<typeparamref name="TFilter"/>) is the same as the options type (<typeparamref name="TOptions"/>),
	/// and implicitly the model type (<typeparamref name="TModel"/>) is used for updates.
	/// It implements <see cref="IProjectedEntity{TProjection, TModel, TOptions}"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The model type (also used for updates and filters). Must be a class with a parameterless constructor.</typeparam>
	/// <typeparam name="TOptions">The type used for query options (also used for filters). Must be a class with a parameterless constructor.</typeparam>
	public class ProjectedEntity<TProjection, TModel, TOptions>
		: ProjectedEntity<TProjection, TModel, TModel, TOptions>, IProjectedEntity<TProjection, TModel, TOptions>
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
		where TOptions : class, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TOptions}"/> class.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TModel, TOptions}"/> (where TModel is used for filter).</param>
		public ProjectedEntity(IEntity<TModel, TModel, TOptions> entity)
			: base(entity)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel, TOptions}"/> class with a custom creator function.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel, TModel, TOptions}"/> (where TModel is used for filter).</param>
		/// <param name="creator">A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.</param>
		public ProjectedEntity(IEntity<TModel, TModel, TOptions> entity, Func<TModel, TProjection> creator)
			: base(entity, creator)
		{
		}
	}

	/// <summary>
	/// A specialized version of <see cref="ProjectedEntity{TProjection, TModel, TOptions}"/>
	/// where the options type (<typeparamref name="TOptions"/>) is <see cref="QueryOptions"/>.
	/// Implicitly, the model type (<typeparamref name="TModel"/>) is used for updates and filters.
	/// It implements <see cref="IProjectedEntity{TProjection, TModel}"/>.
	/// </summary>
	/// <typeparam name="TProjection">The projection type. Must be a class and implement <see cref="IProject{TModel}"/>.</typeparam>
	/// <typeparam name="TModel">The model type (also used for updates and filters). Must be a class with a parameterless constructor.</typeparam>
	public class ProjectedEntity<TProjection, TModel>
		: ProjectedEntity<TProjection, TModel, QueryOptions>, IProjectedEntity<TProjection, TModel>
		where TProjection : class, IProject<TModel>
		where TModel : class, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel}"/> class.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel}"/>.</param>
		public ProjectedEntity(IEntity<TModel> entity)
			: base(entity)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProjectedEntity{TProjection, TModel}"/> class with a custom creator function.
		/// </summary>
		/// <param name="entity">The underlying entity repository implementing <see cref="IEntity{TModel}"/>.</param>
		/// <param name="creator">A function to create instances of <typeparamref name="TProjection"/> from <typeparamref name="TModel"/>.</param>
		public ProjectedEntity(IEntity<TModel> entity, Func<TModel, TProjection> creator)
			: base(entity, creator)
		{
		}
	}
}
