using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines operations for "upserting" entities in a repository.
	/// Upserting means inserting an entity if it does not exist, or updating it if it does.
	/// This interface inherits from <see cref="IAdd{T}"/> and <see cref="IUpdate{T}"/>
	/// as upsert operations often share underlying logic with add and update.
	/// </summary>
	/// <typeparam name="T">The type of the entity to upsert. Must be a class.</typeparam>
	public interface IUpsert<T> : IAdd<T>, IUpdate<T>
		where T : class
	{
		/// <summary>
		/// Asynchronously inserts a single entity if it does not exist, or updates it if it does exist in the repository.
		/// The determination of existence is typically based on the entity's primary key or a unique constraint.
		/// </summary>
		/// <param name="model">The entity instance to upsert.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of entities affected by the upsert operation.
		/// This is often 1 if an insert or update occurred, but can vary based on repository implementation
		/// (e.g., if the operation triggers other changes or if no actual change was needed).
		/// </returns>
		Task<int> UpsertAsync(T model);

		/// <summary>
		/// Asynchronously inserts multiple entities if they do not exist, or updates them if they do exist in the repository.
		/// Each entity in the collection is processed individually for upsertion.
		/// </summary>
		/// <param name="models">An enumerable collection of entity instances to upsert.</param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the total number of entities affected by the upsert operations.
		/// </returns>
		Task<int> UpsertAsync(IEnumerable<T> models);
	}
}
