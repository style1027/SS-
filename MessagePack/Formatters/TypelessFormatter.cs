using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using MessagePack.Internal;

namespace MessagePack.Formatters
{
	/// <summary>
	/// For `object` field that holds derived from `object` value, ex: var arr = new object[] { 1, "a", new Model() };.
	/// </summary>
	// Token: 0x02000123 RID: 291
	public sealed class TypelessFormatter : IMessagePackFormatter<object>, IMessagePackFormatter
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0001CB18 File Offset: 0x0001AD18
		static TypelessFormatter()
		{
			TypelessFormatter.Serializers.TryAdd(typeof(object), (Type _) => delegate(object p1, ref MessagePackWriter p2, object p3, MessagePackSerializerOptions p4)
			{
			});
			TypelessFormatter.Deserializers.TryAdd(typeof(object), (Type _) => delegate(object p1, ref MessagePackReader p2, MessagePackSerializerOptions p3)
			{
				return new object();
			});
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001CD88 File Offset: 0x0001AF88
		private string BuildTypeName(Type type, MessagePackSerializerOptions options)
		{
			if (options.OmitAssemblyVersion)
			{
				string assemblyQualifiedName = type.AssemblyQualifiedName;
				string text = MessagePackSerializerOptions.AssemblyNameVersionSelectorRegex.Replace(assemblyQualifiedName, string.Empty);
				if (Type.GetType(text, false) == null)
				{
					text = assemblyQualifiedName;
				}
				return text;
			}
			return type.AssemblyQualifiedName;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001CDD0 File Offset: 0x0001AFD0
		public void Serialize(ref MessagePackWriter writer, object value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			Type type = value.GetType();
			ThreadsafeTypeKeyHashTable<byte[]> threadsafeTypeKeyHashTable = options.OmitAssemblyVersion ? TypelessFormatter.ShortenedTypeNameCache : TypelessFormatter.FullTypeNameCache;
			byte[] array;
			if (!threadsafeTypeKeyHashTable.TryGetValue(type, out array))
			{
				if (type.GetTypeInfo().IsAnonymous() || TypelessFormatter.UseBuiltinTypes.Contains(type))
				{
					array = null;
				}
				else
				{
					array = StringEncoding.UTF8.GetBytes(this.BuildTypeName(type, options));
				}
				threadsafeTypeKeyHashTable.TryAdd(type, array);
			}
			if (array == null)
			{
				DynamicObjectTypeFallbackFormatter.Instance.Serialize(ref writer, value, options);
				return;
			}
			object formatterDynamicWithVerify = options.Resolver.GetFormatterDynamicWithVerify(type);
			TypelessFormatter.SerializeMethod serializeMethod;
			if (!TypelessFormatter.Serializers.TryGetValue(type, out serializeMethod))
			{
				ThreadsafeTypeKeyHashTable<TypelessFormatter.SerializeMethod> serializers = TypelessFormatter.Serializers;
				lock (serializers)
				{
					if (!TypelessFormatter.Serializers.TryGetValue(type, out serializeMethod))
					{
						TypeInfo typeInfo = type.GetTypeInfo();
						Type type2 = typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
						{
							type
						});
						ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "formatter");
						ParameterExpression parameterExpression2 = Expression.Parameter(typeof(MessagePackWriter).MakeByRefType(), "writer");
						ParameterExpression parameterExpression3 = Expression.Parameter(typeof(object), "value");
						ParameterExpression parameterExpression4 = Expression.Parameter(typeof(MessagePackSerializerOptions), "options");
						MethodInfo runtimeMethod = type2.GetRuntimeMethod("Serialize", new Type[]
						{
							typeof(MessagePackWriter).MakeByRefType(),
							type,
							typeof(MessagePackSerializerOptions)
						});
						serializeMethod = Expression.Lambda<TypelessFormatter.SerializeMethod>(Expression.Call(Expression.Convert(parameterExpression, type2), runtimeMethod, parameterExpression2, typeInfo.IsValueType ? Expression.Unbox(parameterExpression3, type) : Expression.Convert(parameterExpression3, type), parameterExpression4), new ParameterExpression[]
						{
							parameterExpression,
							parameterExpression2,
							parameterExpression3,
							parameterExpression4
						}).Compile();
						TypelessFormatter.Serializers.TryAdd(type, serializeMethod);
					}
				}
			}
			using (SequencePool.Rental rental = options.SequencePool.Rent())
			{
				MessagePackWriter messagePackWriter = writer.Clone(rental.Value);
				messagePackWriter.WriteString(array);
				serializeMethod(formatterDynamicWithVerify, ref messagePackWriter, value, options);
				messagePackWriter.Flush();
				writer.WriteExtensionFormat(new ExtensionResult(100, rental.Value));
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001D060 File Offset: 0x0001B260
		public object Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			checked
			{
				if (reader.NextMessagePackType == MessagePackType.Extension)
				{
					MessagePackReader messagePackReader = reader.CreatePeekReader();
					if (messagePackReader.ReadExtensionFormatHeader().TypeCode == 100)
					{
						reader = messagePackReader;
						ReadOnlySequence<byte> value = reader.ReadStringSequence().Value;
						byte[] array = null;
						ArraySegment<byte> typeName;
						if (!value.IsSingleSegment || !MemoryMarshal.TryGetArray<byte>(value.First, out typeName))
						{
							array = ArrayPool<byte>.Shared.Rent((int)value.Length);
							value.CopyTo(array);
							typeName = new ArraySegment<byte>(array, 0, (int)value.Length);
						}
						object result = this.DeserializeByTypeName(typeName, ref reader, options);
						if (array != null)
						{
							ArrayPool<byte>.Shared.Return(array, false);
						}
						return result;
					}
				}
				return DynamicObjectTypeFallbackFormatter.Instance.Deserialize(ref reader, options);
			}
		}

		/// <summary>
		/// Does not support deserializing of anonymous types
		/// Type should be covered by preceeding resolvers in complex/standard resolver.
		/// </summary>
		// Token: 0x0600060D RID: 1549 RVA: 0x0001D130 File Offset: 0x0001B330
		private object DeserializeByTypeName(ArraySegment<byte> typeName, ref MessagePackReader byteSequence, MessagePackSerializerOptions options)
		{
			Type type;
			if (!TypelessFormatter.TypeCache.TryGetValue(typeName, out type))
			{
				byte[] array = new byte[typeName.Count];
				Buffer.BlockCopy(typeName.Array, typeName.Offset, array, 0, array.Length);
				string text = StringEncoding.UTF8.GetString(array);
				type = options.LoadType(text);
				if (type == null)
				{
					if (TypelessFormatter.IsMscorlib && text.Contains("System.Private.CoreLib"))
					{
						text = text.Replace("System.Private.CoreLib", "mscorlib");
						type = Type.GetType(text, true);
					}
					else if (!TypelessFormatter.IsMscorlib && text.Contains("mscorlib"))
					{
						text = text.Replace("mscorlib", "System.Private.CoreLib");
						type = Type.GetType(text, true);
					}
					else
					{
						type = Type.GetType(text, true);
					}
				}
				TypelessFormatter.TypeCache.TryAdd(array, type);
			}
			options.ThrowIfDeserializingTypeIsDisallowed(type);
			object formatterDynamicWithVerify = options.Resolver.GetFormatterDynamicWithVerify(type);
			TypelessFormatter.DeserializeMethod deserializeMethod;
			if (!TypelessFormatter.Deserializers.TryGetValue(type, out deserializeMethod))
			{
				ThreadsafeTypeKeyHashTable<TypelessFormatter.DeserializeMethod> deserializers = TypelessFormatter.Deserializers;
				lock (deserializers)
				{
					if (!TypelessFormatter.Deserializers.TryGetValue(type, out deserializeMethod))
					{
						TypeInfo typeInfo = type.GetTypeInfo();
						Type type2 = typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
						{
							type
						});
						ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "formatter");
						ParameterExpression parameterExpression2 = Expression.Parameter(typeof(MessagePackReader).MakeByRefType(), "reader");
						ParameterExpression parameterExpression3 = Expression.Parameter(typeof(MessagePackSerializerOptions), "options");
						MethodInfo runtimeMethod = type2.GetRuntimeMethod("Deserialize", new Type[]
						{
							typeof(MessagePackReader).MakeByRefType(),
							typeof(MessagePackSerializerOptions)
						});
						MethodCallExpression methodCallExpression = Expression.Call(Expression.Convert(parameterExpression, type2), runtimeMethod, parameterExpression2, parameterExpression3);
						Expression body = methodCallExpression;
						if (typeInfo.IsValueType)
						{
							body = Expression.Convert(methodCallExpression, typeof(object));
						}
						deserializeMethod = Expression.Lambda<TypelessFormatter.DeserializeMethod>(body, new ParameterExpression[]
						{
							parameterExpression,
							parameterExpression2,
							parameterExpression3
						}).Compile();
						TypelessFormatter.Deserializers.TryAdd(type, deserializeMethod);
					}
				}
			}
			return deserializeMethod(formatterDynamicWithVerify, ref byteSequence, options);
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000208 RID: 520
		public static readonly IMessagePackFormatter<object> Instance = new TypelessFormatter();

		// Token: 0x04000209 RID: 521
		private static readonly ThreadsafeTypeKeyHashTable<TypelessFormatter.SerializeMethod> Serializers = new ThreadsafeTypeKeyHashTable<TypelessFormatter.SerializeMethod>(4, 0.75f);

		// Token: 0x0400020A RID: 522
		private static readonly ThreadsafeTypeKeyHashTable<TypelessFormatter.DeserializeMethod> Deserializers = new ThreadsafeTypeKeyHashTable<TypelessFormatter.DeserializeMethod>(4, 0.75f);

		// Token: 0x0400020B RID: 523
		private static readonly ThreadsafeTypeKeyHashTable<byte[]> FullTypeNameCache = new ThreadsafeTypeKeyHashTable<byte[]>(4, 0.75f);

		// Token: 0x0400020C RID: 524
		private static readonly ThreadsafeTypeKeyHashTable<byte[]> ShortenedTypeNameCache = new ThreadsafeTypeKeyHashTable<byte[]>(4, 0.75f);

		// Token: 0x0400020D RID: 525
		private static readonly AsymmetricKeyHashTable<byte[], ArraySegment<byte>, Type> TypeCache = new AsymmetricKeyHashTable<byte[], ArraySegment<byte>, Type>(new StringArraySegmentByteAscymmetricEqualityComparer());

		// Token: 0x0400020E RID: 526
		private static readonly HashSet<Type> UseBuiltinTypes = new HashSet<Type>
		{
			typeof(bool),
			typeof(sbyte),
			typeof(byte),
			typeof(short),
			typeof(ushort),
			typeof(int),
			typeof(uint),
			typeof(long),
			typeof(ulong),
			typeof(float),
			typeof(double),
			typeof(string),
			typeof(byte[]),
			typeof(bool?),
			typeof(sbyte?),
			typeof(byte?),
			typeof(short?),
			typeof(ushort?),
			typeof(int?),
			typeof(uint?),
			typeof(long?),
			typeof(ulong?),
			typeof(float?),
			typeof(double?)
		};

		// Token: 0x0400020F RID: 527
		private static readonly bool IsMscorlib = typeof(int).AssemblyQualifiedName.Contains("mscorlib");

		// Token: 0x02000196 RID: 406
		// (Invoke) Token: 0x060007C6 RID: 1990
		private delegate void SerializeMethod(object dynamicContractlessFormatter, ref MessagePackWriter writer, object value, MessagePackSerializerOptions options);

		// Token: 0x02000197 RID: 407
		// (Invoke) Token: 0x060007CA RID: 1994
		private delegate object DeserializeMethod(object dynamicContractlessFormatter, ref MessagePackReader reader, MessagePackSerializerOptions options);
	}
}
