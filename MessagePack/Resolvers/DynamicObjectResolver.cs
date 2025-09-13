using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// ObjectResolver by dynamic code generation.
	/// </summary>
	// Token: 0x02000036 RID: 54
	public sealed class DynamicObjectResolver : IFormatterResolver
	{
		// Token: 0x060001DB RID: 475 RVA: 0x0000A7C8 File Offset: 0x000089C8
		private DynamicObjectResolver()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000A7D0 File Offset: 0x000089D0
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicObjectResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x040000E2 RID: 226
		private const string ModuleName = "MessagePack.Resolvers.DynamicObjectResolver";

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000E3 RID: 227
		public static readonly DynamicObjectResolver Instance = new DynamicObjectResolver();

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x040000E4 RID: 228
		public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(DynamicObjectResolver.Instance);

		// Token: 0x040000E5 RID: 229
		internal static readonly Lazy<DynamicAssembly> DynamicAssembly = new Lazy<DynamicAssembly>(() => new DynamicAssembly("MessagePack.Resolvers.DynamicObjectResolver"));

		// Token: 0x0200014B RID: 331
		private static class FormatterCache<T>
		{
			// Token: 0x0600069B RID: 1691 RVA: 0x0001F7EC File Offset: 0x0001D9EC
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
					object formatterDynamic = DynamicObjectResolver.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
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
						DynamicObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), true, true, false);
						return;
					}
					TypeInfo typeInfo2;
					try
					{
						typeInfo2 = DynamicObjectTypeBuilder.BuildType(DynamicObjectResolver.DynamicAssembly.Value, typeof(T), false, false);
					}
					catch (InitAccessorInGenericClassNotSupportedException)
					{
						DynamicObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), false, false, false);
						return;
					}
					if (typeInfo2 == null)
					{
						return;
					}
					DynamicObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)ResolverUtilities.ActivateFormatter(typeInfo2.AsType(), null);
					return;
				}
			}

			// Token: 0x0400028B RID: 651
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
