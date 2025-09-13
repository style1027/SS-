using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000033 RID: 51
	public sealed class DynamicEnumAsStringResolver : IFormatterResolver
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x0000A562 File Offset: 0x00008762
		private DynamicEnumAsStringResolver()
		{
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000A56A File Offset: 0x0000876A
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicEnumAsStringResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000DB RID: 219
		public static readonly DynamicEnumAsStringResolver Instance = new DynamicEnumAsStringResolver();

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x040000DC RID: 220
		public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(DynamicEnumAsStringResolver.Instance);

		// Token: 0x02000147 RID: 327
		private static class FormatterCache<T>
		{
			// Token: 0x06000695 RID: 1685 RVA: 0x0001F658 File Offset: 0x0001D858
			static FormatterCache()
			{
				TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsNullable())
				{
					typeInfo = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					if (!typeInfo.IsEnum)
					{
						return;
					}
					object formatterDynamic = DynamicEnumAsStringResolver.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicEnumAsStringResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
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
					if (!typeInfo.IsEnum)
					{
						return;
					}
					DynamicEnumAsStringResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)new EnumAsStringFormatter<T>();
					return;
				}
			}

			// Token: 0x04000287 RID: 647
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
