using System;

namespace Simpleverse.Repository
{
	/// <summary>
	/// Provides extension methods for <see cref="Action{T}"/> delegates.
	/// </summary>
	public static class ActionExtensions
	{
		/// <summary>
		/// Executes an action on a new instance of <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">The type of the object. Must be a reference type and have a parameterless constructor.</typeparam>
		/// <param name="action">The action to execute on the new instance.</param>
		/// <returns>The new instance of <typeparamref name="T"/> after the action has been executed.</returns>
		public static T Get<T>(this Action<T> action) where T : class, new()
			=> Get(action, () => new T());

		/// <summary>
		/// Executes an action on an instance of <typeparamref name="T"/> created by the provided factory function.
		/// </summary>
		/// <typeparam name="T">The type of the object.</typeparam>
		/// <param name="action">The action to execute on the instance. Can be null.</param>
		/// <param name="createInstance">A function that creates an instance of <typeparamref name="T"/>.</param>
		/// <returns>The instance of <typeparamref name="T"/> after the action has been executed, or the newly created instance if the action is null.</returns>
		public static T Get<T>(this Action<T> action, Func<T> createInstance)
		{
			var instance = createInstance();
			if (action == null)
				return instance;

			action(instance);
			return instance;
		}
	}
}
