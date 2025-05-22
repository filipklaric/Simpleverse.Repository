using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Simpleverse.Repository
{
	/// <summary>
	/// Provides global settings for the Simpleverse.Repository library.
	/// </summary>
	public static class Settings
	{
		/// <summary>
		/// Gets or sets a value indicating whether the <see cref="ChangeTracking.ChangeProxyFactory"/>
		/// should enforce that all overridable properties on class proxies are virtual and not final.
		/// Defaults to <c>true</c>. If set to <c>false</c>, non-virtual properties might not be correctly tracked.
		/// </summary>
		public static bool ForceUseOfVirtualProperties { get; set; } = true;

		/// <summary>
		/// Gets or sets the <see cref="ILoggerFactory"/> used by the repository components to create loggers.
		/// If not set, <see cref="NullLoggerFactory.Instance"/> will be used, resulting in no logging.
		/// </summary>
		/// <example>
		/// <code>
		/// // Example: Setting a logger factory (e.g., in ASP.NET Core Startup.cs)
		/// Simpleverse.Repository.Settings.LoggerFactory = app.ApplicationServices.GetService&lt;ILoggerFactory&gt;();
		/// </code>
		/// </example>
		public static ILoggerFactory LoggerFactory { get; set; }

		/// <summary>
		/// Gets a logger instance for the specified type <typeparamref name="T"/>.
		/// If <see cref="LoggerFactory"/> is not set, a <see cref="NullLogger"/> instance is returned.
		/// </summary>
		/// <typeparam name="T">The type for which to create the logger.</typeparam>
		/// <returns>An <see cref="ILogger"/> instance.</returns>
		public static ILogger GetLogger<T>()
		{
			if (LoggerFactory == null)
				return NullLogger.Instance;

			return LoggerFactory.CreateLogger<T>();
		}
	}
}
