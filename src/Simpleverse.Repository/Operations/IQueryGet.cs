using System;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines operations for retrieving a single entity or a projection of an entity from a repository.
	/// </summary>
	/// <typeparam name="TModel">The primary model type of the entity. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering query operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options. Must be a class.</typeparam>
	public interface IQueryGet<TModel, TFilter, TOptions>
		where TModel : class
		where TFilter : class
		where TOptions : class
	{
		/// <summary>
		/// Asynchronously retrieves a single entity of type <typeparamref name="TModel"/> based on the provided filter and options.
		/// If multiple entities match the criteria, the behavior depends on the repository implementation (often, the first one is returned).
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter. Can be null if no specific filtering is needed beyond what might be implied by <paramref name="optionsSetup"/> or repository defaults.</param>
		/// <param name="optionsSetup">An action to configure query options (e.g., specific fields to retrieve if supported by the projection mechanism). Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the retrieved entity of type <typeparamref name="TModel"/>, or null if no entity matches the criteria.
		/// </returns>
		Task<TModel> GetAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);

		/// <summary>
		/// Asynchronously retrieves a single entity, projecting it to type <typeparamref name="T"/>, based on the provided filter and options.
		/// This is useful for retrieving specific views or subsets of the entity data.
		/// If multiple entities match the criteria, the behavior depends on the repository implementation.
		/// </summary>
		/// <typeparam name="T">The type to project the retrieved entity to.</typeparam>
		/// <param name="filterSetup">An action to configure the filter. Can be null.</param>
		/// <param name="optionsSetup">An action to configure query options, which might influence the projection. Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the retrieved entity projected to type <typeparamref name="T"/>, or null if no entity matches the criteria or the projection results in null.
		/// </returns>
		Task<T> GetAsync<T>(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);
	}
}
