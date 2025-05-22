namespace Simpleverse.Repository.Entity
{
	/// <summary>
	/// Defines the contract for an object that acts as a projection of a model of type <typeparamref name="T"/>.
	/// </summary>
	/// <typeparam name="T">The type of the underlying model that this projection wraps or represents.</typeparam>
	public interface IProject<out T>
	{
		/// <summary>
		/// Gets the underlying model instance.
		/// </summary>
		public T Model { get; }
	}
}
