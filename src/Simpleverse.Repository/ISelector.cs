namespace Simpleverse.Repository
{
	/// <summary>
	/// Represents a marker interface for selectors.
	/// Selectors are typically used to specify columns or fields in query operations,
	/// such as for ordering or projections. Concrete implementations will define
	/// how a member or property is selected.
	/// </summary>
	/// <remarks>
	/// This interface itself does not define any members. Its purpose is to provide
	/// a common type for different selector implementations. For example, you might have
	/// a `ColumnSelector` or `PropertySelector` that implements this interface.
	/// </remarks>
	public interface ISelector
	{
	}
}