using System.Collections.Generic;

namespace Simpleverse.Repository.ChangeTracking
{
	/// <summary>
	/// Defines the contract for an object that tracks its own changes.
	/// </summary>
	public interface IChangeTrack
	{
		/// <summary>
		/// Gets a value indicating whether the object has changed since it was last cleared.
		/// </summary>
		public bool IsChanged { get; }

		/// <summary>
		/// Gets an enumerable collection of strings representing the names of the properties that have changed.
		/// </summary>
		public IEnumerable<string> Changed { get; }

		/// <summary>
		/// Clears the change tracking information, marking the object as unchanged.
		/// </summary>
		void Clear();
	}
}
