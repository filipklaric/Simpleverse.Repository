using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines operations for retrieving lists of entities or their projections from a repository.
	/// </summary>
	/// <typeparam name="TModel">The primary model type of the entities. Must be a class.</typeparam>
	/// <typeparam name="TFilter">The type used for filtering query operations. Must be a class.</typeparam>
	/// <typeparam name="TOptions">The type used for specifying query options (e.g., paging, sorting). Must be a class.</typeparam>
	public interface IQueryList<TModel, TFilter, TOptions>
		where TModel : class
		where TFilter : class
		where TOptions : class
	{
		/// <summary>
		/// Asynchronously retrieves a list of entities of type <typeparamref name="TModel"/> based on the provided filter and options.
		/// </summary>
		/// <param name="filterSetup">An action to configure the filter. Can be null if no filtering is needed beyond what's implied by <paramref name="optionsSetup"/> or repository defaults.</param>
		/// <param name="optionsSetup">An action to configure query options (e.g., paging, sorting). Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an enumerable collection of retrieved entities of type <typeparamref name="TModel"/>.
		/// Returns an empty collection if no entities match the criteria.
		/// </returns>
		Task<IEnumerable<TModel>> ListAsync(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);

		/// <summary>
		/// Asynchronously retrieves a list of entities, projecting them to type <typeparamref name="T"/>, based on the provided filter and options.
		/// This is useful for retrieving lists of specific views or subsets of entity data.
		/// </summary>
		/// <typeparam name="T">The type to project the retrieved entities to.</typeparam>
		/// <param name="filterSetup">An action to configure the filter. Can be null.</param>
		/// <param name="optionsSetup">An action to configure query options, which might influence the projection. Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an enumerable collection of retrieved entities projected to type <typeparamref name="T"/>.
		/// Returns an empty collection if no entities match the criteria or if the projection results in an empty set.
		/// </returns>
		Task<IEnumerable<T>> ListAsync<T>(Action<TFilter> filterSetup = null, Action<TOptions> optionsSetup = null);

		/// <summary>
		/// Asynchronously retrieves a list of entities of type <typeparamref name="TModel"/> using explicitly provided filter and options objects.
		/// </summary>
		/// <param name="filter">The filter object to apply. Can be null if not filtering.</param>
		/// <param name="options">The options object to apply (e.g., for paging, sorting). Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an enumerable collection of retrieved entities of type <typeparamref name="TModel"/>.
		/// Returns an empty collection if no entities match the criteria.
		/// </returns>
		Task<IEnumerable<TModel>> ListAsync(TFilter filter, TOptions options);

		/// <summary>
		/// Asynchronously retrieves a list of entities, projecting them to type <typeparamref name="T"/>, using explicitly provided filter and options objects.
		/// </summary>
		/// <typeparam name="T">The type to project the retrieved entities to.</typeparam>
		/// <param name="filter">The filter object to apply. Can be null if not filtering.</param>
		/// <param name="options">The options object to apply (e.g., for paging, sorting), which might influence the projection. Can be null.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an enumerable collection of retrieved entities projected to type <typeparamref name="T"/>.
		/// Returns an empty collection if no entities match the criteria or if the projection results in an empty set.
		/// </returns>
		Task<IEnumerable<T>> ListAsync<T>(TFilter filter, TOptions options);
	}
}
