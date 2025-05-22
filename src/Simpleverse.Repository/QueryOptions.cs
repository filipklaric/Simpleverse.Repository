namespace Simpleverse.Repository
{
	/// <summary>
	/// Represents basic query options. This class can be inherited to add more specific options.
	/// Implements <see cref="IQueryOptions"/>.
	/// </summary>
	public class QueryOptions : IQueryOptions
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="QueryOptions"/> class.
		/// </summary>
		public QueryOptions()
		{
		}
	}

	/// <summary>
	/// Defines the contract for query options.
	/// This interface can be implemented by classes that provide options for querying data.
	/// </summary>
	public interface IQueryOptions
	{

	}
}
