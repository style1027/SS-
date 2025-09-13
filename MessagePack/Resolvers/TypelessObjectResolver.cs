using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Used for `object` fields/collections, ex: var arr = new object[] { 1, "a", new Model() };
	/// The runtime type of value in object field, should be covered by one of resolvers in complex/standard resolver.
	/// <see cref="T:MessagePack.Resolvers.TypelessObjectResolver" /> should be placed before DynamicObjectTypeFallbackResolver and <see cref="T:MessagePack.Formatters.PrimitiveObjectFormatter" /> in resolvers list.
	/// Deserializer uses Namespace.TypeName, AssemblyName to get runtime type in destination app, so that combination must be present in destination app.
	/// Serialized binary is valid MessagePack binary used ext-format and custom typecode(100).
	/// Inside ext - assembly qualified type name, and serialized object.
	/// </summary>
	// Token: 0x02000047 RID: 71
	public sealed class TypelessObjectResolver : IFormatterResolver
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0000BBEC File Offset: 0x00009DEC
		private TypelessObjectResolver()
		{
		}

		/// <inheritdoc />
		// Token: 0x06000214 RID: 532 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return TypelessObjectResolver.Cache<T>.Formatter;
		}

		// Token: 0x04000121 RID: 289
		public static readonly IFormatterResolver Instance = new TypelessObjectResolver();

		// Token: 0x04000122 RID: 290
		private static readonly IFormatterResolver[] Resolvers = new IFormatterResolver[]
		{
			ForceSizePrimitiveObjectResolver.Instance,
			ContractlessStandardResolverAllowPrivate.Instance
		};

		// Token: 0x02000162 RID: 354
		private static class Cache<T>
		{
			// Token: 0x060006C7 RID: 1735 RVA: 0x000203DC File Offset: 0x0001E5DC
			static Cache()
			{
				if (typeof(T).IsAbstract || typeof(T).IsInterface)
				{
					TypelessObjectResolver.Cache<T>.Formatter = new ForceTypelessFormatter<T>();
				}
				if (typeof(T) == typeof(object))
				{
					TypelessObjectResolver.Cache<T>.Formatter = (IMessagePackFormatter<T>)TypelessFormatter.Instance;
					return;
				}
				IFormatterResolver[] resolvers = TypelessObjectResolver.Resolvers;
				for (int i = 0; i < resolvers.Length; i++)
				{
					IMessagePackFormatter<T> formatter = resolvers[i].GetFormatter<T>();
					if (formatter != null)
					{
						TypelessObjectResolver.Cache<T>.Formatter = formatter;
					}
				}
			}

			// Token: 0x040002AE RID: 686
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
