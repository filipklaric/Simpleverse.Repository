using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Simpleverse.Repository.ChangeTracking
{
	/// <summary>
	/// Factory for creating dynamic proxy types that implement <see cref="IChangeTrack"/>
	/// to track changes to properties.
	/// </summary>
	public static class ChangeProxyFactory
	{
		// NOTES
		// Online C# to IL disassembler: https://sharplab.io/
		// OpCodes documentation: https://learn.microsoft.com/en-us/dotnet/api/system.reflection.emit.opcodes?view=net-8.0

		private static readonly ConcurrentDictionary<Type, Type> _typeCache = new ConcurrentDictionary<Type, Type>();

		/// <summary>
		/// Creates an instance of a dynamic proxy for the given type <typeparamref name="T"/>.
		/// The proxy will implement <see cref="IChangeTrack"/> and intercept property setters
		/// to record changes.
		/// Generated proxy types are cached for performance.
		/// </summary>
		/// <typeparam name="T">The type (interface or class) to proxy.
		/// If <typeparamref name="T"/> is a class, it must have a parameterless constructor.
		/// If <typeparamref name="T"/> is an interface, all its properties must be readable and writable.
		/// If <see cref="Settings.ForceUseOfVirtualProperties"/> is true and <typeparamref name="T"/> is a class, all writable properties must be virtual and not final.
		/// </typeparam>
		/// <returns>An instance of the generated proxy type, cast to <typeparamref name="T"/>.</returns>
		/// <exception cref="NotSupportedException">
		/// Thrown under several conditions:
		/// - If <typeparamref name="T"/> is a class without a parameterless constructor.
		/// - If <typeparamref name="T"/> is an interface and contains any properties that are not readable and writable.
		/// - If <see cref="Settings.ForceUseOfVirtualProperties"/> is true, and <typeparamref name="T"/> is a class with writable properties that are not virtual or are final.
		/// - If <typeparamref name="T"/> (or its implemented interfaces) has multiple properties with the same name but different property types.
		/// </exception>
		public static T Create<T>()
		{
			Type typeOfT = typeof(T);

			if (_typeCache.TryGetValue(typeOfT, out Type changeTrackerType))
			{
				return (T)Activator.CreateInstance(changeTrackerType);
			}

			var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
				new AssemblyName { Name = $"{typeOfT.Name}_ProxyAssembly" }, // Provide a more descriptive assembly name
				AssemblyBuilderAccess.Run
			);

			var moduleBuilder = assemblyBuilder.DefineDynamicModule(
				$"{nameof(ChangeProxyFactory)}.{typeOfT.Name}_ProxyModule" // More descriptive module name
			);

			var typeName = $"{typeOfT.FullName}_ChangeProxy_{Guid.NewGuid()}"; // Ensure unique type name
			var builder = moduleBuilder
				.DefineType(
					typeName,
					TypeAttributes.Public | TypeAttributes.Class
				);

			// Implement IChangeTrack and related helper methods/properties
			var onChangeMethod = builder.AddIChangeTrackImplementation(typeOfT);
			// Implement the target type T (interface or class properties)
			builder.AddTargetTypeImplementation(typeOfT, onChangeMethod);

#if NETSTANDARD2_0
			var generatedType = builder.CreateTypeInfo().AsType();
#else
			var generatedType = builder.CreateType();
#endif

			_typeCache.TryAdd(typeOfT, generatedType);
			return (T)Activator.CreateInstance(generatedType);
		}

		#region ChangeTrack

		private static MethodInfo AddIChangeTrackImplementation(this TypeBuilder builder, Type typeOfT)
		{
			var typeofIChangeTrack = typeof(IChangeTrack);
			builder.AddInterfaceImplementation(typeofIChangeTrack);

			var typeOfChangeTrack = typeof(ChangeTrack);
			var changesFieldInfo = builder.DefineField("_changes", typeOfChangeTrack, FieldAttributes.Private);

			builder.AddConstructor(typeOfT, changesFieldInfo);
			builder.AddChangesFieldRedirectProperty(changesFieldInfo, typeOfChangeTrack.GetProperty(nameof(IChangeTrack.IsChanged)));
			builder.AddChangesFieldRedirectProperty(changesFieldInfo, typeOfChangeTrack.GetProperty(nameof(IChangeTrack.Changed)));
			var trackMethod = builder.AddSetChangedMethod(changesFieldInfo);
			builder.AddClearMethod(changesFieldInfo);

			return trackMethod;
		}

		private static void AddConstructor(this TypeBuilder builder, Type typeOfT, FieldInfo changesFieldInfo)
		{
			var constructor = builder.DefineConstructor(
				MethodAttributes.Public,
				CallingConventions.Standard,
				Type.EmptyTypes
			);

			var emitter = constructor.GetILGenerator();
			emitter.Emit(OpCodes.Nop);
			if (!typeOfT.IsInterface)
			{
			var parentConstructor = typeOfT.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
											   .FirstOrDefault(x => x.GetParameters().Length == 0);
				if (parentConstructor == null)
					throw new NotSupportedException($"Class proxy type '{typeOfT.FullName}' must have a parameterless constructor (public or private).");

				emitter.Emit(OpCodes.Ldarg_0);
				emitter.Emit(OpCodes.Call, parentConstructor);
			}
			emitter.Emit(OpCodes.Ldarg_0);
			emitter.Emit(OpCodes.Newobj, typeof(ChangeTrack).GetConstructor(Type.EmptyTypes));
			emitter.Emit(OpCodes.Stfld, changesFieldInfo);
			emitter.Emit(OpCodes.Ret);
		}

		private static void AddChangesFieldRedirectProperty(this TypeBuilder builder, FieldInfo changesField, PropertyInfo propertyInfo)
		{
			var property = builder.DefineProperty(
				propertyInfo.Name,
				PropertyAttributes.None,
				propertyInfo.PropertyType,
				propertyInfo.CanWrite ? new Type[] { propertyInfo.PropertyType } : Type.EmptyTypes
			);

			const MethodAttributes getSetAttr =
				MethodAttributes.Public
				| MethodAttributes.Virtual
				| MethodAttributes.HideBySig;

			var currGetPropMthdBldr = builder
				.DefineMethod(
					"get_" + property.Name,
					getSetAttr,
					property.PropertyType,
					Type.EmptyTypes
				);

			var currGetIl = currGetPropMthdBldr.GetILGenerator();
			currGetIl.Emit(OpCodes.Ldarg_0);
			currGetIl.Emit(OpCodes.Ldfld, changesField);
			currGetIl.Emit(OpCodes.Callvirt, propertyInfo.GetGetMethod());
			currGetIl.Emit(OpCodes.Ret);
		}

		private static MethodInfo AddSetChangedMethod(this TypeBuilder builder, FieldInfo changesField)
		{
			const MethodAttributes getSetAttr =
				MethodAttributes.Private
				| MethodAttributes.Virtual
				| MethodAttributes.HideBySig;

			var method = builder.DefineMethod(
				nameof(ChangeTrack.SetChanged),
				getSetAttr,
				typeof(void),
				new[] { typeof(string) }
			);

			var ilGen = method.GetILGenerator();
			ilGen.Emit(OpCodes.Ldarg_0);
			ilGen.Emit(OpCodes.Ldfld, changesField);
			ilGen.Emit(OpCodes.Ldarg_1);
			ilGen.Emit(OpCodes.Callvirt, changesField.FieldType.GetMethod(nameof(ChangeTrack.SetChanged)));
			ilGen.Emit(OpCodes.Ret);

			return method;
		}

		private static void AddClearMethod(this TypeBuilder builder, FieldInfo changesField)
		{
			const MethodAttributes getSetAttr =
				MethodAttributes.Public
				| MethodAttributes.Virtual
				| MethodAttributes.HideBySig;

			var method = builder.DefineMethod(
				nameof(IChangeTrack.Clear),
				getSetAttr,
				typeof(void),
				Type.EmptyTypes
			);

			var ilGen = method.GetILGenerator();
			ilGen.Emit(OpCodes.Ldarg_0);
			ilGen.Emit(OpCodes.Ldfld, changesField);
			ilGen.Emit(OpCodes.Callvirt, changesField.FieldType.GetMethod(nameof(IChangeTrack.Clear)));
			ilGen.Emit(OpCodes.Ret);
		}

		#endregion

		#region ProxyImplementation

		private static void AddTargetTypeImplementation(this TypeBuilder typeBuilder, Type typeOfT, MethodInfo onChangeMethod)
		{
			var properties = ExtractProperties(typeOfT);

			if (typeOfT.IsInterface)
			{
				if (properties.Any(x => !x.CanWrite))
					throw new NotSupportedException("Non write interface properties are not supported.");

				typeBuilder.AddInterfaceImplementation(typeOfT);
			}
			else
			{
				if (Settings.ForceUseOfVirtualProperties)
				{
					if (properties.Any(x => x.CanWrite && (!x.SetMethod.IsVirtual || x.SetMethod.IsFinal)))
						throw new NotSupportedException("Non virtual or final write properties are not supported.");
				}

				typeBuilder.SetParent(typeOfT);
			}

			foreach (var property in properties)
			{
				if (typeOfT.IsInterface)
					typeBuilder.AddInterfaceProxyProperty(typeOfT, property, onChangeMethod);
				else
					typeBuilder.AddProxyProperty(typeOfT, property, onChangeMethod);
			}
		}

		private static IEnumerable<PropertyInfo> ExtractProperties(Type type)
		{
			if (!type.IsInterface)
				return type.GetProperties();

			var interfaceTypes = ExtractInterfaces(type);

			var properties = interfaceTypes
				.SelectMany(x => x.GetProperties())
				.GroupBy(x => x.Name)
				.ToArray();

			var duplicateProperties = properties
				.Where(group => group.Select(p => p.PropertyType).Distinct().Count() > 1) // Check if properties with the same name have different types
				.SelectMany(group => group)
				.ToArray();

			if (duplicateProperties.Any())
			{
				var ex = new NotSupportedException(
					"Multiple properties with the same name but different types across implemented interfaces are not supported. " +
					"Ensure all properties with the same name in the interface hierarchy have the same property type."
				);
				ex.Data.Add(
					"DuplicateProperties",
					duplicateProperties.Select(p => $"{p.DeclaringType.FullName}.{p.Name} (Type: {p.PropertyType.FullName})").ToList()
				);
				throw ex;
			}

			// If a property is defined in multiple interfaces (with the same type), just take the first one.
			return properties.Select(group => group.First());
		}

		private static IEnumerable<Type> ExtractInterfaces(Type type)
		{
			var interfaceTypes = new List<Type>();
			// Get interfaces directly implemented by the current type
			foreach (var typeOfInterface in type.GetInterfaces())
			{
				// Recursively call ExtractInterfaces for each direct interface
				// to get interfaces it might inherit.
				interfaceTypes.AddRange(ExtractInterfaces(typeOfInterface));
			}

			// If the type itself is an interface, add it to the list.
			if (type.IsInterface)
				interfaceTypes.Add(type);

			// Using Distinct to ensure each interface type is listed only once,
			// even if it's inherited multiple times through different paths.
			return interfaceTypes.Distinct();
		}

		private static void AddInterfaceProxyProperty(this TypeBuilder typeBuilder, Type typeOfT, PropertyInfo sourceProperty, MethodInfo onChangeMethod)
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
			EmitTrackChange(setMethodBody, propertyName, propertyType, onChangeMethod);
			setMethodBody.Emit(OpCodes.Ret);

			property.SetSetMethod(setMethod);
			typeBuilder.DefineMethodOverride(setMethod, sourceProperty.SetMethod);
		}

		private static void AddProxyProperty(this TypeBuilder typeBuilder, Type typeOfT, PropertyInfo sourceProperty, MethodInfo onChangeMethod)
		{
			if (!sourceProperty.CanWrite)
				return;

			if (!sourceProperty.SetMethod.IsVirtual)
				return;

			if (sourceProperty.SetMethod.IsFinal)
				return;

			var propertyName = sourceProperty.Name;
			var propertyType = sourceProperty.PropertyType;

			const MethodAttributes getSetAttr =
				MethodAttributes.Public
				| MethodAttributes.Virtual
				| MethodAttributes.HideBySig;

			var getMethod = typeBuilder.DefineMethod(
				"override_get_" + propertyName,
				getSetAttr,
				propertyType,
				Type.EmptyTypes
			);

			var getMethodBody = getMethod.GetILGenerator();
			getMethodBody.Emit(OpCodes.Ldarg_0);
			getMethodBody.Emit(OpCodes.Call, sourceProperty.GetMethod);
			getMethodBody.Emit(OpCodes.Ret);

			typeBuilder.DefineMethodOverride(getMethod, sourceProperty.GetMethod);

			var setMethod = typeBuilder.DefineMethod(
				"overriade_set_" + propertyName,
				getSetAttr,
				null,
				new[] { propertyType }
			);

			// store value in private field and set the isdirty flag
			var setMethodBody = setMethod.GetILGenerator();
			setMethodBody.Emit(OpCodes.Ldarg_0);
			setMethodBody.Emit(OpCodes.Ldarg_1);
			setMethodBody.Emit(OpCodes.Call, sourceProperty.SetMethod);
			EmitTrackChange(setMethodBody, propertyName, propertyType, onChangeMethod);
			setMethodBody.Emit(OpCodes.Ret);

			typeBuilder.DefineMethodOverride(setMethod, sourceProperty.SetMethod);
		}

		private static void EmitTrackChange(ILGenerator setMethodIl, string propertyName, Type propertyType, MethodInfo onChangeMethod)
		{
			setMethodIl.Emit(OpCodes.Ldarg_0);
			setMethodIl.Emit(OpCodes.Ldstr, propertyName);
			setMethodIl.Emit(OpCodes.Call, onChangeMethod);
		}

		#endregion
	}
}
