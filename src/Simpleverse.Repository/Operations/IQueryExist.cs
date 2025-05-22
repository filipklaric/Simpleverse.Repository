using System;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines an operation to check for the existence of entities in a repository based on filter criteria.
	/// </summary>
	/// <typeparam name="TFilter">The type used for filtering which entities to check for existence. Must be a class.</typeparam>
	public interface IQueryExist<TFilter>
		where TFilter : class
	{
		/// <summary>
		/// Asynchronously checks if any entity exists in the repository that matches the specified filter criteria.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter. If null, the method may check for the existence of any entity, depending on the repository implementation.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result is true if at least one entity matching the filter exists; otherwise, false.
		/// </returns>
		Task<bool> ExistsAsync(Action<TFilter> filterSetup = null);
	}
}
