using System;
using System.Linq.Expressions;
using System.Reflection;

namespace Simpleverse.Repository
{
	/// <summary>
	/// Provides helper methods for working with LINQ expressions, particularly for extracting member information.
	/// </summary>
	public static class ExpressionHelper
	{
		/// <summary>
		/// Gets the <see cref="MemberInfo"/> for the property or field accessed in the given expression.
		/// </summary>
		/// <typeparam name="T">The type of the object containing the member.</typeparam>
		/// <typeparam name="R">The type of the member.</typeparam>
		/// <param name="expression">The expression to analyze (e.g., <c>x => x.PropertyName</c>).</param>
		/// <returns>The <see cref="MemberInfo"/> for the accessed member.</returns>
		/// <exception cref="ArgumentNullException">If <paramref name="expression"/> is null.</exception>
		/// <exception cref="ArgumentException">If the expression body is not a <see cref="MemberExpression"/> or a <see cref="UnaryExpression"/> wrapping a <see cref="MemberExpression"/>.</exception>
		public static MemberInfo GetMember<T, R>(Expression<Func<T, R>> expression)
		{
			if (expression == null)
				throw new ArgumentNullException(nameof(expression));

			var lambda = (LambdaExpression)expression;

			MemberExpression memberExpression;
			if (lambda.Body is UnaryExpression unaryExpression)
			{
				// Handles expressions like x => (object)x.ValueTypeProperty
				if (unaryExpression.Operand is MemberExpression operandMemberExpression)
					memberExpression = operandMemberExpression;
				else
					throw new ArgumentException("The operand of the unary expression must be a MemberExpression.", nameof(expression));
			}
			else if (lambda.Body is MemberExpression bodyMemberExpression)
			{
				memberExpression = bodyMemberExpression;
			}
			else
			{
				throw new ArgumentException("The expression body must be a MemberExpression or a UnaryExpression wrapping a MemberExpression.", nameof(expression));
			}

			return memberExpression.Member;
		}

		/// <summary>
		/// Gets the name of the property or field accessed in the given expression.
		/// </summary>
		/// <typeparam name="T">The type of the object containing the member.</typeparam>
		/// <typeparam name="R">The type of the member.</typeparam>
		/// <param name="expression">The expression to analyze (e.g., <c>x => x.PropertyName</c>).</param>
		/// <returns>The name of the accessed member.</returns>
		/// <exception cref="ArgumentNullException">If <paramref name="expression"/> is null.</exception>
		/// <exception cref="ArgumentException">If the expression body is not a <see cref="MemberExpression"/> or a <see cref="UnaryExpression"/> wrapping a <see cref="MemberExpression"/>.</exception>
		public static string GetMemberName<T, R>(Expression<Func<T, R>> expression)
			=> GetMember(expression).Name;
	}
}
