using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000079 RID: 121
	internal static class ImmutableCollectionGetFormatterHelper
	{
		// Token: 0x06000387 RID: 903 RVA: 0x00016340 File Offset: 0x00014540
		internal static object GetFormatter(Type t)
		{
			TypeInfo typeInfo = t.GetTypeInfo();
			if (typeInfo.IsGenericType)
			{
				Type genericTypeDefinition = typeInfo.GetGenericTypeDefinition();
				bool flag = genericTypeDefinition.GetTypeInfo().IsNullable();
				Type type = flag ? typeInfo.GenericTypeArguments[0] : null;
				Type genericType;
				if (ImmutableCollectionGetFormatterHelper.FormatterMap.TryGetValue(genericTypeDefinition, out genericType))
				{
					return ImmutableCollectionGetFormatterHelper.CreateInstance(genericType, typeInfo.GenericTypeArguments, Array.Empty<object>());
				}
				if (flag && type.IsConstructedGenericType && type.GetGenericTypeDefinition() == typeof(ImmutableArray<>))
				{
					return ImmutableCollectionGetFormatterHelper.CreateInstance(typeof(NullableFormatter<>), new Type[]
					{
						type
					}, Array.Empty<object>());
				}
			}
			return null;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000163E5 File Offset: 0x000145E5
		private static object CreateInstance(Type genericType, Type[] genericTypeArguments, params object[] arguments)
		{
			return Activator.CreateInstance(genericType.MakeGenericType(genericTypeArguments), arguments);
		}

		// Token: 0x0400019B RID: 411
		private static readonly Dictionary<Type, Type> FormatterMap = new Dictionary<Type, Type>
		{
			{
				typeof(ImmutableArray<>),
				typeof(ImmutableArrayFormatter<>)
			},
			{
				typeof(ImmutableList<>),
				typeof(ImmutableListFormatter<>)
			},
			{
				typeof(ImmutableDictionary<, >),
				typeof(ImmutableDictionaryFormatter<, >)
			},
			{
				typeof(ImmutableHashSet<>),
				typeof(ImmutableHashSetFormatter<>)
			},
			{
				typeof(ImmutableSortedDictionary<, >),
				typeof(ImmutableSortedDictionaryFormatter<, >)
			},
			{
				typeof(ImmutableSortedSet<>),
				typeof(ImmutableSortedSetFormatter<>)
			},
			{
				typeof(ImmutableQueue<>),
				typeof(ImmutableQueueFormatter<>)
			},
			{
				typeof(ImmutableStack<>),
				typeof(ImmutableStackFormatter<>)
			},
			{
				typeof(IImmutableList<>),
				typeof(InterfaceImmutableListFormatter<>)
			},
			{
				typeof(IImmutableDictionary<, >),
				typeof(InterfaceImmutableDictionaryFormatter<, >)
			},
			{
				typeof(IImmutableQueue<>),
				typeof(InterfaceImmutableQueueFormatter<>)
			},
			{
				typeof(IImmutableSet<>),
				typeof(InterfaceImmutableSetFormatter<>)
			},
			{
				typeof(IImmutableStack<>),
				typeof(InterfaceImmutableStackFormatter<>)
			}
		};
	}
}
