using System.Collections.Generic;

namespace Simpleverse.Repository
{
	/// <summary>
	/// Represents a collection of order by clauses to be applied to a query.
	/// This class provides a fluent interface for building up sorting criteria.
	/// </summary>
	public class OrderBy
	{
		/// <summary>
		/// Gets or sets the list of order by clauses. Each clause is a tuple containing an <see cref="ISelector"/>
		/// and an <see cref="OrderDirection"/>.
		/// </summary>
		public List<(ISelector selector, OrderDirection direction)> Clauses { get; set; } = new List<(ISelector selector, OrderDirection direction)>();

		/// <summary>
		/// Adds an ascending order by clause for the specified selector.
		/// </summary>
		/// <param name="selector">The selector representing the property or field to order by.</param>
		/// <returns>The current <see cref="OrderBy"/> instance, allowing for fluent chaining of calls.</returns>
		public OrderBy By(ISelector selector)
		{
			Clauses.Add((selector, OrderDirection.Ascending));
			return this;
		}

		/// <summary>
		/// Adds a descending order by clause for the specified selector.
		/// </summary>
		/// <param name="selector">The selector representing the property or field to order by.</param>
		/// <returns>The current <see cref="OrderBy"/> instance, allowing for fluent chaining of calls.</returns>
		public OrderBy ByDescending(ISelector selector)
		{
			Clauses.Add((selector, OrderDirection.Descending));
			return this;
		}
	}

	/// <summary>
	/// Specifies the direction of a sort operation.
	/// </summary>
	public enum OrderDirection
	{
		/// <summary>
		/// Sorts in descending order.
		/// </summary>
		Descending = 0,
		/// <summary>
		/// Sorts in ascending order.
		/// </summary>
		Ascending = 1
	}
}
