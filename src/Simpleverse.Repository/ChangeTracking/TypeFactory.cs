using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Simpleverse.Repository.ChangeTracking
{
	/// <summary>
	/// Factory for creating dynamic proxy types that implement a given interface <typeparamref name="T"/>.
	/// This is primarily used to create concrete implementations of interfaces at runtime.
	/// </summary>
	public static class TypeFactory
	{
		// NOTES
		// Online C# to IL disassembler: https://sharplab.io/
		// OpCodes documentation: https://learn.microsoft.com/en-us/dotnet/api/system.reflection.emit.opcodes?view=net-8.0

		private static readonly ConcurrentDictionary<Type, Type> _typeCache = new ConcurrentDictionary<Type, Type>();

		/// <summary>
		/// Creates an instance of a type that implements the interface <typeparamref name="T"/>.
		/// If <typeparamref name="T"/> is a class, an instance of <typeparamref name="T"/> itself is returned.
		/// If <typeparamref name="T"/> is an interface, a dynamic proxy type implementing <typeparamref name="T"/> is generated (or retrieved from cache)
		/// and an instance of this proxy type is returned.
		/// </summary>
		/// <typeparam name="T">The type (interface or class) to create an instance of. Must be a reference type.</typeparam>
		/// <param name="constructorParams">An array of arguments to match the parameters of the constructor to invoke.
		/// If <typeparamref name="T"/> is an interface, the generated proxy type will have a default parameterless constructor, so this array should be empty or null.
		/// If <typeparamref name="T"/> is a class, these parameters will be passed to its constructor.</param>
		/// <returns>An instance of <typeparamref name="T"/> or an instance of a proxy type implementing <typeparamref name="T"/>.</returns>
		/// <exception cref="NotSupportedException">Thrown if <typeparamref name="T"/> is not a class or an interface type.</exception>
		/// <exception cref="MissingMethodException">Thrown if a constructor of class <typeparamref name="T"/> that matches the specified arguments cannot be found.</exception>
		public static T Create<T>(params object[] constructorParams)
			where T : class
		{
			var type = GetType<T>();
			return (T)Activator.CreateInstance(type, constructorParams);
		}

		private static Type GetType<T>()
			where T : class // Added constraint to match Create<T> for consistency, though GetType is private
		{
			Type typeOfT = typeof(T);
			if (typeOfT.IsClass)
				return typeOfT; // If T is already a class, no need to generate a proxy

			if (!typeOfT.IsInterface)
				throw new NotSupportedException("Only class or interface types are supported for dynamic proxy generation.");

			Type compositeType = null;
			if (_typeCache.TryGetValue(typeOfT, out compositeType))
				return compositeType; // Return cached type if available

			var assemblyName = new AssemblyName { Name = $"{typeOfT.Name}_ImplAssembly" };
			var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
			var moduleBuilder = assemblyBuilder.DefineDynamicModule($"{nameof(TypeFactory)}.{typeOfT.Name}_ImplModule");

			var typeName = $"{typeOfT.FullName}_Impl_{Guid.NewGuid()}";
			var builder = moduleBuilder.DefineType(typeName, TypeAttributes.Public | TypeAttributes.Class);

			builder.AddTargetTypeImplementation(typeOfT); // Implements the interface T

#if NETSTANDARD2_0
			compositeType = builder.CreateTypeInfo().AsType();
#else
			compositeType = builder.CreateType();
#endif

			_typeCache.TryAdd(typeOfT, compositeType);
			return compositeType;
		}

		#region TypeImplementation

		private static void AddTargetTypeImplementation(this TypeBuilder typeBuilder, Type typeOfT)
		{
			typeBuilder.AddInterfaceImplementation(typeOfT);

			var properties = ExtractProperties(typeOfT);
			foreach (var property in properties)
			{
				typeBuilder.ImplementProperty(property);
			}
		}

		private static IEnumerable<PropertyInfo> ExtractProperties(Type type)
		{
			var interfaceTypes = ExtractInterfaces(type);
			return
				interfaceTypes
					.SelectMany(x => x.GetProperties())
					.GroupBy(x => x.Name)
					.Select(x => x.First());
		}

		private static IEnumerable<Type> ExtractInterfaces(Type type)
		{
			var interfaceTypes = new List<Type>();
			// Get interfaces directly implemented by the current type
			var directInterfaces = type.GetInterfaces();
			foreach (var typeOfInterface in directInterfaces)
			{
				// Recursively call ExtractInterfaces for each direct interface
				// to get interfaces it might inherit.
				interfaceTypes.AddRange(ExtractInterfaces(typeOfInterface));
			}
			// Add the direct interfaces of the current type as well
			interfaceTypes.AddRange(directInterfaces);

			// If the type itself is an interface, add it to the list.
			// This ensures that if ExtractInterfaces is called with an interface type,
			// that interface itself is included in the result.
			if (type.IsInterface)
			{
				interfaceTypes.Add(type);
			}

			// Using Distinct to ensure each interface type is listed only once,
			// even if it's inherited multiple times through different paths.
			return interfaceTypes.Distinct();
		}

		private static void ImplementProperty(this TypeBuilder typeBuilder, PropertyInfo sourceProperty)
		{
			var propertyName = sourceProperty.Name;
			var propertyType = sourceProperty.PropertyType;

			var field = typeBuilder.DefineField("_" + propertyName, propertyType, FieldAttributes.Private);

			var property = typeBuilder.DefineProperty(
				propertyName,
				PropertyAttributes.None,
				propertyType,
				new[] { propertyType }
			);

			const MethodAttributes getSetAttr =
				MethodAttributes.Public
				| MethodAttributes.Virtual
				| MethodAttributes.HideBySig;

			var getMethod = typeBuilder.DefineMethod(
				"get_" + propertyName,
				getSetAttr,
				propertyType,
				Type.EmptyTypes
			);

			var getMethodBody = getMethod.GetILGenerator();
			getMethodBody.Emit(OpCodes.Ldarg_0);
			getMethodBody.Emit(OpCodes.Ldfld, field);
			getMethodBody.Emit(OpCodes.Ret);

			property.SetGetMethod(getMethod);
			typeBuilder.DefineMethodOverride(getMethod, sourceProperty.GetMethod);

			var setMethod = typeBuilder.DefineMethod(
				"set_" + propertyName,
				getSetAttr,
				null,
				new[] { propertyType }
			);

			var setMethodBody = setMethod.GetILGenerator();
			setMethodBody.Emit(OpCodes.Ldarg_0);
			setMethodBody.Emit(OpCodes.Ldarg_1);
			setMethodBody.Emit(OpCodes.Stfld, field);
			setMethodBody.Emit(OpCodes.Ret);

			property.SetSetMethod(setMethod);
			typeBuilder.DefineMethodOverride(setMethod, sourceProperty.SetMethod);
		}

		#endregion
	}
}
