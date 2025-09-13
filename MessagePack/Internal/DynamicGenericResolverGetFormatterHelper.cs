using System;
using System.Buffers;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	// Token: 0x0200005F RID: 95
	internal static class DynamicGenericResolverGetFormatterHelper
	{
		// Token: 0x060002FF RID: 767 RVA: 0x00012278 File Offset: 0x00010478
		internal static object GetFormatter(Type t)
		{
			TypeInfo typeInfo = t.GetTypeInfo();
			if (!t.IsArray)
			{
				if (typeInfo.IsGenericType)
				{
					Type genericTypeDefinition = typeInfo.GetGenericTypeDefinition();
					bool flag = genericTypeDefinition.GetTypeInfo().IsNullable();
					Type type = flag ? typeInfo.GenericTypeArguments[0] : null;
					if (genericTypeDefinition == typeof(KeyValuePair<, >))
					{
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(KeyValuePairFormatter<, >), typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					if (typeInfo.FullName.StartsWith("System.Tuple"))
					{
						Type genericType = null;
						switch (typeInfo.GenericTypeArguments.Length)
						{
						case 1:
							genericType = typeof(TupleFormatter<>);
							break;
						case 2:
							genericType = typeof(TupleFormatter<, >);
							break;
						case 3:
							genericType = typeof(TupleFormatter<, , >);
							break;
						case 4:
							genericType = typeof(TupleFormatter<, , , >);
							break;
						case 5:
							genericType = typeof(TupleFormatter<, , , , >);
							break;
						case 6:
							genericType = typeof(TupleFormatter<, , , , , >);
							break;
						case 7:
							genericType = typeof(TupleFormatter<, , , , , , >);
							break;
						case 8:
							genericType = typeof(TupleFormatter<, , , , , , , >);
							break;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(genericType, typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					if (typeInfo.FullName.StartsWith("System.ValueTuple"))
					{
						Type genericType2 = null;
						switch (typeInfo.GenericTypeArguments.Length)
						{
						case 1:
							genericType2 = typeof(ValueTupleFormatter<>);
							break;
						case 2:
							genericType2 = typeof(ValueTupleFormatter<, >);
							break;
						case 3:
							genericType2 = typeof(ValueTupleFormatter<, , >);
							break;
						case 4:
							genericType2 = typeof(ValueTupleFormatter<, , , >);
							break;
						case 5:
							genericType2 = typeof(ValueTupleFormatter<, , , , >);
							break;
						case 6:
							genericType2 = typeof(ValueTupleFormatter<, , , , , >);
							break;
						case 7:
							genericType2 = typeof(ValueTupleFormatter<, , , , , , >);
							break;
						case 8:
							genericType2 = typeof(ValueTupleFormatter<, , , , , , , >);
							break;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(genericType2, typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					if (genericTypeDefinition == typeof(ArraySegment<>))
					{
						if (typeInfo.GenericTypeArguments[0] == typeof(byte))
						{
							return ByteArraySegmentFormatter.Instance;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(ArraySegmentFormatter<>), typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					else if (genericTypeDefinition == typeof(Memory<>))
					{
						if (typeInfo.GenericTypeArguments[0] == typeof(byte))
						{
							return ByteMemoryFormatter.Instance;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(MemoryFormatter<>), typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					else if (genericTypeDefinition == typeof(ReadOnlyMemory<>))
					{
						if (typeInfo.GenericTypeArguments[0] == typeof(byte))
						{
							return ByteReadOnlyMemoryFormatter.Instance;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(ReadOnlyMemoryFormatter<>), typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					else if (genericTypeDefinition == typeof(ReadOnlySequence<>))
					{
						if (typeInfo.GenericTypeArguments[0] == typeof(byte))
						{
							return ByteReadOnlySequenceFormatter.Instance;
						}
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(ReadOnlySequenceFormatter<>), typeInfo.GenericTypeArguments, Array.Empty<object>());
					}
					else
					{
						if (flag)
						{
							return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(NullableFormatter<>), new Type[]
							{
								type
							}, Array.Empty<object>());
						}
						Type genericType3;
						if (DynamicGenericResolverGetFormatterHelper.FormatterMap.TryGetValue(genericTypeDefinition, out genericType3))
						{
							return DynamicGenericResolverGetFormatterHelper.CreateInstance(genericType3, typeInfo.GenericTypeArguments, Array.Empty<object>());
						}
					}
				}
				else
				{
					if (typeInfo.IsEnum)
					{
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(GenericEnumFormatter<>), new Type[]
						{
							t
						}, Array.Empty<object>());
					}
					if (t == typeof(IEnumerable))
					{
						return NonGenericInterfaceEnumerableFormatter.Instance;
					}
					if (t == typeof(ICollection))
					{
						return NonGenericInterfaceCollectionFormatter.Instance;
					}
					if (t == typeof(IList))
					{
						return NonGenericInterfaceListFormatter.Instance;
					}
					if (t == typeof(IDictionary))
					{
						return NonGenericInterfaceDictionaryFormatter.Instance;
					}
					if (typeof(IList).GetTypeInfo().IsAssignableFrom(typeInfo))
					{
						if (typeInfo.DeclaredConstructors.Any((ConstructorInfo x) => x.GetParameters().Length == 0))
						{
							return Activator.CreateInstance(typeof(NonGenericListFormatter<>).MakeGenericType(new Type[]
							{
								t
							}));
						}
					}
					if (typeof(IDictionary).GetTypeInfo().IsAssignableFrom(typeInfo))
					{
						if (typeInfo.DeclaredConstructors.Any((ConstructorInfo x) => x.GetParameters().Length == 0))
						{
							return Activator.CreateInstance(typeof(NonGenericDictionaryFormatter<>).MakeGenericType(new Type[]
							{
								t
							}));
						}
					}
				}
				Type type2 = typeInfo.ImplementedInterfaces.FirstOrDefault((Type x) => x.GetTypeInfo().IsConstructedGenericType() && x.GetGenericTypeDefinition() == typeof(IDictionary<, >));
				if (type2 != null)
				{
					if (typeInfo.DeclaredConstructors.Any((ConstructorInfo x) => x.GetParameters().Length == 0))
					{
						Type type3 = type2.GenericTypeArguments[0];
						Type type4 = type2.GenericTypeArguments[1];
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(GenericDictionaryFormatter<, , >), new Type[]
						{
							type3,
							type4,
							t
						}, Array.Empty<object>());
					}
				}
				Type type5 = typeInfo.ImplementedInterfaces.FirstOrDefault((Type x) => x.GetTypeInfo().IsConstructedGenericType() && (x.GetGenericTypeDefinition() == typeof(IDictionary<, >) || x.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<, >)));
				if (type5 != null)
				{
					Type type6 = type5.GenericTypeArguments[0];
					Type type7 = type5.GenericTypeArguments[1];
					Type[] source = new Type[]
					{
						typeof(IDictionary<, >).MakeGenericType(new Type[]
						{
							type6,
							type7
						}),
						typeof(IReadOnlyDictionary<, >).MakeGenericType(new Type[]
						{
							type6,
							type7
						}),
						typeof(IEnumerable<>).MakeGenericType(new Type[]
						{
							typeof(KeyValuePair<, >).MakeGenericType(new Type[]
							{
								type6,
								type7
							})
						})
					};
					foreach (ConstructorInfo constructorInfo in typeInfo.DeclaredConstructors)
					{
						ParameterInfo[] parameters = constructorInfo.GetParameters();
						if (parameters.Length == 1 && source.Any((Type allowedType) => parameters[0].ParameterType.IsAssignableFrom(allowedType)))
						{
							return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(GenericReadOnlyDictionaryFormatter<, , >), new Type[]
							{
								type6,
								type7,
								t
							}, Array.Empty<object>());
						}
					}
				}
				Type type8 = typeInfo.ImplementedInterfaces.FirstOrDefault((Type x) => x.GetTypeInfo().IsConstructedGenericType() && x.GetGenericTypeDefinition() == typeof(ICollection<>));
				if (type8 != null)
				{
					if (typeInfo.DeclaredConstructors.Any((ConstructorInfo x) => x.GetParameters().Length == 0))
					{
						Type type9 = type8.GenericTypeArguments[0];
						return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(GenericCollectionFormatter<, >), new Type[]
						{
							type9,
							t
						}, Array.Empty<object>());
					}
				}
				foreach (Type type10 in from x in typeInfo.ImplementedInterfaces
				where x.GetTypeInfo().IsConstructedGenericType() && x.GetGenericTypeDefinition() == typeof(IEnumerable<>)
				select x)
				{
					Type type11 = type10.GenericTypeArguments[0];
					Type c = typeof(IEnumerable<>).MakeGenericType(new Type[]
					{
						type11
					});
					foreach (ConstructorInfo constructorInfo2 in typeInfo.DeclaredConstructors)
					{
						ParameterInfo[] parameters2 = constructorInfo2.GetParameters();
						if (parameters2.Length == 1 && parameters2[0].ParameterType.IsAssignableFrom(c))
						{
							return DynamicGenericResolverGetFormatterHelper.CreateInstance(typeof(GenericEnumerableFormatter<, >), new Type[]
							{
								type11,
								t
							}, Array.Empty<object>());
						}
					}
				}
				return null;
			}
			int arrayRank = t.GetArrayRank();
			if (arrayRank == 1)
			{
				if (t.GetElementType() == typeof(byte))
				{
					return ByteArrayFormatter.Instance;
				}
				return Activator.CreateInstance(typeof(ArrayFormatter<>).MakeGenericType(new Type[]
				{
					t.GetElementType()
				}));
			}
			else
			{
				if (arrayRank == 2)
				{
					return Activator.CreateInstance(typeof(TwoDimensionalArrayFormatter<>).MakeGenericType(new Type[]
					{
						t.GetElementType()
					}));
				}
				if (arrayRank == 3)
				{
					return Activator.CreateInstance(typeof(ThreeDimensionalArrayFormatter<>).MakeGenericType(new Type[]
					{
						t.GetElementType()
					}));
				}
				if (arrayRank == 4)
				{
					return Activator.CreateInstance(typeof(FourDimensionalArrayFormatter<>).MakeGenericType(new Type[]
					{
						t.GetElementType()
					}));
				}
				return null;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00012BD0 File Offset: 0x00010DD0
		private static object CreateInstance(Type genericType, Type[] genericTypeArguments, params object[] arguments)
		{
			return Activator.CreateInstance(genericType.MakeGenericType(genericTypeArguments), arguments);
		}

		// Token: 0x04000178 RID: 376
		private static readonly Dictionary<Type, Type> FormatterMap = new Dictionary<Type, Type>
		{
			{
				typeof(List<>),
				typeof(ListFormatter<>)
			},
			{
				typeof(LinkedList<>),
				typeof(LinkedListFormatter<>)
			},
			{
				typeof(Queue<>),
				typeof(QueueFormatter<>)
			},
			{
				typeof(Stack<>),
				typeof(StackFormatter<>)
			},
			{
				typeof(HashSet<>),
				typeof(HashSetFormatter<>)
			},
			{
				typeof(ReadOnlyCollection<>),
				typeof(ReadOnlyCollectionFormatter<>)
			},
			{
				typeof(IList<>),
				typeof(InterfaceListFormatter2<>)
			},
			{
				typeof(ICollection<>),
				typeof(InterfaceCollectionFormatter2<>)
			},
			{
				typeof(IEnumerable<>),
				typeof(InterfaceEnumerableFormatter<>)
			},
			{
				typeof(Dictionary<, >),
				typeof(DictionaryFormatter<, >)
			},
			{
				typeof(IDictionary<, >),
				typeof(InterfaceDictionaryFormatter<, >)
			},
			{
				typeof(SortedDictionary<, >),
				typeof(SortedDictionaryFormatter<, >)
			},
			{
				typeof(SortedList<, >),
				typeof(SortedListFormatter<, >)
			},
			{
				typeof(ILookup<, >),
				typeof(InterfaceLookupFormatter<, >)
			},
			{
				typeof(IGrouping<, >),
				typeof(InterfaceGroupingFormatter<, >)
			},
			{
				typeof(ObservableCollection<>),
				typeof(ObservableCollectionFormatter<>)
			},
			{
				typeof(ReadOnlyObservableCollection<>),
				typeof(ReadOnlyObservableCollectionFormatter<>)
			},
			{
				typeof(IReadOnlyList<>),
				typeof(InterfaceReadOnlyListFormatter<>)
			},
			{
				typeof(IReadOnlyCollection<>),
				typeof(InterfaceReadOnlyCollectionFormatter<>)
			},
			{
				typeof(ISet<>),
				typeof(InterfaceSetFormatter<>)
			},
			{
				typeof(ConcurrentBag<>),
				typeof(ConcurrentBagFormatter<>)
			},
			{
				typeof(ConcurrentQueue<>),
				typeof(ConcurrentQueueFormatter<>)
			},
			{
				typeof(ConcurrentStack<>),
				typeof(ConcurrentStackFormatter<>)
			},
			{
				typeof(ReadOnlyDictionary<, >),
				typeof(ReadOnlyDictionaryFormatter<, >)
			},
			{
				typeof(IReadOnlyDictionary<, >),
				typeof(InterfaceReadOnlyDictionaryFormatter<, >)
			},
			{
				typeof(ConcurrentDictionary<, >),
				typeof(ConcurrentDictionaryFormatter<, >)
			},
			{
				typeof(Lazy<>),
				typeof(LazyFormatter<>)
			}
		};
	}
}
