using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines an operation to replace a set of entities matching a filter with a new collection of entities.
	/// This is typically implemented as a bulk delete of matching entities followed by a bulk insert of the new entities.
	/// </summary>
	/// <typeparam name="TModel">The type of the model entity. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering which entities to replace. Must be a class.</typeparam>
	public interface IReplace<TModel, TFilter>
		where TModel : class
		where TFilter : class
	{
		/// <summary>
		/// Asynchronously replaces entities in the repository that match the specified filter criteria
		/// with a new collection of entities.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter that determines which existing entities will be deleted.
		/// If null, the behavior is repository-specific (it might delete all entities or throw an error; careful usage is advised).</param>
		/// <param name="models">An enumerable collection of new entity instances to be added after the deletion.
		/// If null or empty, this might result in only a delete operation being performed.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result is a tuple containing:
		/// - <c>Deleted</c>: The number of entities successfully deleted.
		/// - <c>Added</c>: The number of new entities successfully added.
		/// </returns>
		Task<(int Deleted, int Added)> ReplaceAsync(
			Action<TFilter> filterSetup,
			IEnumerable<TModel> models
		);
	}
}
