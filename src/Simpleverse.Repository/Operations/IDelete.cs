using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines operations for deleting entities from a repository based on model instances.
	/// </summary>
	/// <typeparam name="T">The type of the entity to delete. Must be a class.</typeparam>
	public interface IDelete<T>
		where T : class
	{
		/// <summary>
		/// Asynchronously deletes a single entity from the repository.
		/// </summary>
		/// <param name="model">The entity instance to delete.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result is true if the entity was successfully deleted; otherwise, false.
		/// </returns>
		Task<bool> DeleteAsync(T model);

		/// <summary>
		/// Asynchronously deletes multiple entities from the repository.
		/// </summary>
		/// <param name="models">An enumerable collection of entity instances to delete.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the total number of entities successfully deleted.
		/// </returns>
		Task<int> DeleteAsync(IEnumerable<T> models);
	}

	/// <summary>
	/// Extends the <see cref="IDelete{TModel}"/> interface to support deleting entities
	/// based on a filter and options, in addition to deleting by model instances.
	/// </summary>
	/// <typeparam name="TModel">The type of the model entity to delete. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering which entities to delete.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying options for the delete operation (e.g., query options if applicable).</typeparam>
	public interface IDelete<TModel, TFilter, TOptions> : IDelete<TModel>
		where TModel : class
		where TFilter : class
		where TOptions : class
	{
		/// <summary>
		/// Asynchronously deletes entities from the repository that match the specified filter criteria.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter. If null, all entities may be targeted, depending on the repository implementation.</param>
		/// <param name="optionsSetup">An action to configure options for the delete operation. Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the total number of entities successfully deleted.
		/// </returns>
		Task<int> DeleteAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);
	}
}