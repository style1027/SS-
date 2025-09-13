using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// ObjectResolver by dynamic code generation, allow private member.
	/// </summary>
	// Token: 0x02000037 RID: 55
	public sealed class DynamicObjectResolverAllowPrivate : IFormatterResolver
	{
		// Token: 0x060001DD RID: 477 RVA: 0x0000A7D7 File Offset: 0x000089D7
		private DynamicObjectResolverAllowPrivate()
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000A7DF File Offset: 0x000089DF
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicObjectResolverAllowPrivate.FormatterCache<T>.Formatter;
		}

		// Token: 0x040000E6 RID: 230
		public static readonly DynamicObjectResolverAllowPrivate Instance = new DynamicObjectResolverAllowPrivate();

		// Token: 0x0200014D RID: 333
		private static class FormatterCache<T>
		{
			// Token: 0x0600069F RID: 1695 RVA: 0x0001F930 File Offset: 0x0001DB30
			static FormatterCache()
			{
				TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsInterface || typeInfo.IsAbstract)
				{
					return;
				}
				if (typeInfo.IsNullable())
				{
					typeInfo = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					object formatterDynamic = DynamicObjectResolverAllowPrivate.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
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
						DynamicObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), true, true, false);
						return;
					}
					DynamicObjectResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), false, false, true);
					return;
				}
			}

			// Token: 0x0400028D RID: 653
			internal static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
