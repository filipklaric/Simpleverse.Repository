using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines operations for updating entities in a repository based on model instances.
	/// </summary>
	/// <typeparam name="T">The type of the entity to update. Must be a class.
	/// This type usually contains the complete representation of the entity or the fields to be updated.</typeparam>
	public interface IUpdate<T>
		where T : class
	{
		/// <summary>
		/// Asynchronously updates a single entity in the repository based on the provided model instance.
		/// The entity to be updated is typically identified by a key within the <paramref name="model"/>.
		/// </summary>
		/// <param name="model">The entity instance containing the updated values.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of entities successfully updated (typically 1 if successful, or 0 if not found or not updated).
		/// </returns>
		Task<int> UpdateAsync(T model);

		/// <summary>
		/// Asynchronously updates multiple entities in the repository based on the provided collection of model instances.
		/// Each entity in the collection is updated individually.
		/// </summary>
		/// <param name="models">An enumerable collection of entity instances containing the updated values.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the total number of entities successfully updated.
		/// </returns>
		Task<int> UpdateAsync(IEnumerable<T> models);
	}

	/// <summary>
	/// Defines an operation for updating entities in a repository based on a filter and an update specification.
	/// This allows for bulk or conditional updates without fetching the entities first.
	/// </summary>
	/// <typeparam name="TUpdate">The type representing the update specification (e.g., a class with properties to set). Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering which entities to update. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying options for the update operation. Must be a class.</typeparam>
	public interface IUpdate<TUpdate, TFilter, TOptions>
		where TUpdate : class
		where TFilter : class
		where TOptions : class
	{
		/// <summary>
		/// Asynchronously updates entities in the repository that match the specified filter criteria,
		/// applying the changes defined in the update specification.
		/// </summary>
		/// <param name="updateSetup">An action to configure the update specification, defining what changes to apply (e.g., setting property values).</param>
		/// <param name="filterSetup">An action to configure the filter that determines which entities to update. If null, all entities might be targeted, depending on repository implementation (use with caution).</param>
		/// <param name="optionsSetup">An action to configure options for the update operation. Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the total number of entities successfully updated.
		/// </returns>
		Task<int> UpdateAsync(Action<TUpdate> updateSetup, Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);
	}
}
