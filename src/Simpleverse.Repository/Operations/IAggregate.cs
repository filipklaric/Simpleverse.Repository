using System;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines basic aggregate operations (Max, Min) on a repository without filtering.
	/// </summary>
	public interface IAggregate
	{
		/// <summary>
		/// Asynchronously retrieves the maximum value of a specified column.
		/// </summary>
		/// <typeparam name="TResult">The type of the result. Must be a value type (struct).</typeparam>
		/// <param name="columnName">The name of the column to find the maximum value for.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the maximum value found in the column, or null if the column has no values or all values are null.
		/// </returns>
		Task<TResult?> MaxAsync<TResult>(string columnName)
			where TResult : struct;

		/// <summary>
		/// Asynchronously retrieves the minimum value of a specified column.
		/// </summary>
		/// <typeparam name="TResult">The type of the result. Must be a value type (struct).</typeparam>
		/// <param name="columnName">The name of the column to find the minimum value for.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the minimum value found in the column, or null if the column has no values or all values are null.
		/// </returns>
		Task<TResult?> MinAsync<TResult>(string columnName)
			where TResult : struct;
	}

	/// <summary>
	/// Extends the <see cref="IAggregate"/> interface to support aggregate operations with filtering.
	/// </summary>
	/// <typeparam name="TFilter">The type used for filtering the data before aggregation.</typeparam>
	public interface IAggregate<TFilter> : IAggregate
	{
		/// <summary>
		/// Asynchronously retrieves the maximum value of a specified column, applying a filter.
		/// </summary>
		/// <typeparam name="TResult">The type of the result. Must be a value type (struct).</typeparam>
		/// <param name="columnName">The name of the column to find the maximum value for.</param>
		/// <param name="filterSetup">An action to configure the filter to be applied before aggregation. Can be null for no filtering.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the maximum value found in the filtered column, or null if no matching records are found or the column values are null.
		/// </returns>
		Task<TResult?> MaxAsync<TResult>(string columnName, Action<TFilter> filterSetup = null)
			where TResult : struct;

		/// <summary>
		/// Asynchronously retrieves the minimum value of a specified column, applying a filter.
		/// </summary>
		/// <typeparam name="TResult">The type of the result. Must be a value type (struct).</typeparam>
		/// <param name="columnName">The name of the column to find the minimum value for.</param>
		/// <param name="filterSetup">An action to configure the filter to be applied before aggregation. Can be null for no filtering.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the minimum value found in the filtered column, or null if no matching records are found or the column values are null.
		/// </returns>
		Task<TResult?> MinAsync<TResult>(string columnName, Action<TFilter> filterSetup = null)
			where TResult : struct;
	}
}
