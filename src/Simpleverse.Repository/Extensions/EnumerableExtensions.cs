using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Simpleverse.Repository.Extensions
{
	/// <summary>
	/// Provides extension methods for <see cref="IEnumerable{T}"/> collections.
	/// </summary>
	public static class EnumerableExtensions
	{
		/// <summary>
		/// Concatenates the elements of a collection, using the specified separator between each element.
		/// Each element is converted to its string representation using the provided culture or <see cref="CultureInfo.InvariantCulture"/> if null.
		/// </summary>
		/// <typeparam name="T">The type of the elements in the collection.</typeparam>
		/// <param name="values">The collection of elements to concatenate.</param>
		/// <param name="separator">The character to use as a separator.</param>
		/// <param name="culture">The culture-specific formatting information to use when converting elements to strings. Defaults to <see cref="CultureInfo.InvariantCulture"/> if null.</param>
		/// <returns>A string that consists of the elements in <paramref name="values"/> delimited by the <paramref name="separator"/> character.
		/// If <paramref name="values"/> is null or empty, the method returns an empty string.</returns>
		/// <example>
		/// <code>
		/// var numbers = new[] { 1, 2, 3 };
		/// var joined = numbers.Join(','); // Result: "1,2,3"
		///
		/// var dates = new[] { new DateTime(2023, 1, 15), new DateTime(2023, 2, 20) };
		/// var specificCulture = new CultureInfo("fr-FR");
		/// var joinedDates = dates.Join(';', specificCulture); // Result might be "15/01/2023;20/02/2023" depending on culture
		/// </code>
		/// </example>
		public static string Join<T>(this IEnumerable<T> values, char separator, CultureInfo culture = null)
		{
			if (values == null)
				return string.Empty;

			culture ??= CultureInfo.InvariantCulture;
			var formatedValues = values.Select(x => string.Format(culture, "{0}", x));
			return string.Join(separator.ToString(), formatedValues);
		}
	}
}
