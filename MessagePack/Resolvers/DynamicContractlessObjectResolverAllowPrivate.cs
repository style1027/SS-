using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// ObjectResolver by dynamic code generation, no needs MessagePackObject attribute and serialized key as string, allow private member.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public sealed class DynamicContractlessObjectResolverAllowPrivate : IFormatterResolver
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x0000A827 File Offset: 0x00008A27
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicContractlessObjectResolverAllowPrivate.FormatterCache<T>.Formatter;
		}

		// Token: 0x040000EA RID: 234
		public static readonly DynamicContractlessObjectResolverAllowPrivate Instance = new DynamicContractlessObjectResolverAllowPrivate();

		// Token: 0x02000150 RID: 336
		private static class FormatterCache<T>
		{
			// Token: 0x060006A4 RID: 1700 RVA: 0x0001FB3C File Offset: 0x0001DD3C
			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					return;
				}
				TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsInterface || typeInfo.IsAbstract)
				{
					return;
				}
				if (typeInfo.IsNullable())
				{
					typeInfo = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					object formatterDynamic = DynamicContractlessObjectResolverAllowPrivate.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicContractlessObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
					{
						typeInfo.AsType()
					}), new object[]
					{
						formatterDynamic
					});
					return;
				}
				else
				{
					if (typeInfo.IsAnonymous())
					{
						DynamicContractlessObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), true, true, false);
						return;
					}
					DynamicContractlessObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), true, true, true);
					return;
				}
			}

			// Token: 0x04000290 RID: 656
			internal static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
