using System;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using MessagePack.Internal;

namespace MessagePack.Formatters
{
	/// <summary>
	/// This formatter can serialize any value whose static type is <see cref="T:System.Object" />
	/// for which another resolver can provide a formatter for the runtime type.
	/// Its deserialization is limited to forwarding all calls to the <see cref="T:MessagePack.Formatters.PrimitiveObjectFormatter" />.
	/// </summary>
	// Token: 0x02000102 RID: 258
	public sealed class DynamicObjectTypeFallbackFormatter : IMessagePackFormatter<object>, IMessagePackFormatter
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0001A9F4 File Offset: 0x00018BF4
		private DynamicObjectTypeFallbackFormatter()
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001A9FC File Offset: 0x00018BFC
		public void Serialize(ref MessagePackWriter writer, object value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			Type type = value.GetType();
			TypeInfo typeInfo = type.GetTypeInfo();
			if (type == typeof(object))
			{
				writer.WriteMapHeader(0);
				return;
			}
			if (PrimitiveObjectFormatter.IsSupportedType(type, typeInfo, value) && !(value is IDictionary) && !(value is ICollection))
			{
				PrimitiveObjectFormatter.Instance.Serialize(ref writer, value, options);
				return;
			}
			object formatterDynamicWithVerify = options.Resolver.GetFormatterDynamicWithVerify(type);
			DynamicObjectTypeFallbackFormatter.SerializeMethod serializeMethod;
			if (!DynamicObjectTypeFallbackFormatter.SerializerDelegates.TryGetValue(type, out serializeMethod))
			{
				ThreadsafeTypeKeyHashTable<DynamicObjectTypeFallbackFormatter.SerializeMethod> serializerDelegates = DynamicObjectTypeFallbackFormatter.SerializerDelegates;
				lock (serializerDelegates)
				{
					if (!DynamicObjectTypeFallbackFormatter.SerializerDelegates.TryGetValue(type, out serializeMethod))
					{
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
						serializeMethod = Expression.Lambda<DynamicObjectTypeFallbackFormatter.SerializeMethod>(Expression.Call(Expression.Convert(parameterExpression, type2), runtimeMethod, parameterExpression2, typeInfo.IsValueType ? Expression.Unbox(parameterExpression3, type) : Expression.Convert(parameterExpression3, type), parameterExpression4), new ParameterExpression[]
						{
							parameterExpression,
							parameterExpression2,
							parameterExpression3,
							parameterExpression4
						}).Compile();
						DynamicObjectTypeFallbackFormatter.SerializerDelegates.TryAdd(type, serializeMethod);
					}
				}
			}
			serializeMethod(formatterDynamicWithVerify, ref writer, value, options);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001ABEC File Offset: 0x00018DEC
		public object Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return PrimitiveObjectFormatter.Instance.Deserialize(ref reader, options);
		}

		// Token: 0x040001E7 RID: 487
		public static readonly IMessagePackFormatter<object> Instance = new DynamicObjectTypeFallbackFormatter();

		// Token: 0x040001E8 RID: 488
		private static readonly ThreadsafeTypeKeyHashTable<DynamicObjectTypeFallbackFormatter.SerializeMethod> SerializerDelegates = new ThreadsafeTypeKeyHashTable<DynamicObjectTypeFallbackFormatter.SerializeMethod>(4, 0.75f);

		// Token: 0x02000191 RID: 401
		// (Invoke) Token: 0x060007A6 RID: 1958
		private delegate void SerializeMethod(object dynamicFormatter, ref MessagePackWriter writer, object value, MessagePackSerializerOptions options);
	}
}
