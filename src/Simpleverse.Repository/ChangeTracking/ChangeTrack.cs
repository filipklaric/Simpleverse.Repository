using System.Collections.Generic;
using System.Linq;

namespace Simpleverse.Repository.ChangeTracking
{
	/// <summary>
	/// Implements the <see cref="IChangeTrack"/> interface to track changes to an object.
	/// It maintains a list of property names that have been modified.
	/// </summary>
	public class ChangeTrack : IChangeTrack
	{
		private HashSet<string> _changed;

		/// <summary>
		/// Gets a value indicating whether any properties have been changed.
		/// </summary>
		public bool IsChanged
			=> _changed.Count > 0;

		/// <summary>
		/// Gets an enumerable collection of the names of the properties that have been changed.
		/// </summary>
		public IEnumerable<string> Changed
			=> _changed.ToArray();

		/// <summary>
		/// Initializes a new instance of the <see cref="ChangeTrack"/> class.
		/// The list of changed properties is initially empty.
		/// </summary>
		public ChangeTrack()
		{
			Clear();
		}

		/// <summary>
		/// Marks the specified property as changed.
		/// If the property was already marked as changed, this method has no effect.
		/// </summary>
		/// <param name="name">The name of the property that was changed.</param>
		public void SetChanged(string name)
			=> _changed.Add(name);

		/// <summary>
		/// Clears the list of changed properties.
		/// After calling this method, <see cref="IsChanged"/> will be false and <see cref="Changed"/> will be empty.
		/// </summary>
		public void Clear()
			=> _changed = new HashSet<string>();
	}
}
