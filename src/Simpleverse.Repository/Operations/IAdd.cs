using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simpleverse.Repository.Operations
{
	/// <summary>
	/// Defines the contract for adding entities to a repository.
	/// </summary>
	/// <typeparam name="T">The type of the entity to add. Must be a class.</typeparam>
	public interface IAdd<T>
		where T : class
	{
		/// <summary>
		/// Adds a single entity to the repository asynchronously.
		/// </summary>
		/// <param name="model">The entity to add.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains the number of entities added (typically 1 if successful, or 0 if not).</returns>
		Task<int> AddAsync(T model);

		/// <summary>
		/// Adds multiple entities to the repository asynchronously.
		/// </summary>
		/// <param name="models">The collection of entities to add.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains the total number of entities successfully added.</returns>
		Task<int> AddAsync(IEnumerable<T> models);
	}
}
