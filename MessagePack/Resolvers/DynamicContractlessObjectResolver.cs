using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// ObjectResolver by dynamic code generation, no needs MessagePackObject attribute and serialized key as string.
	/// </summary>
	// Token: 0x02000038 RID: 56
	public sealed class DynamicContractlessObjectResolver : IFormatterResolver
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x0000A7F2 File Offset: 0x000089F2
		private DynamicContractlessObjectResolver()
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000A820 File Offset: 0x00008A20
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicContractlessObjectResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x040000E7 RID: 231
		public static readonly DynamicContractlessObjectResolver Instance = new DynamicContractlessObjectResolver();

		// Token: 0x040000E8 RID: 232
		private const string ModuleName = "MessagePack.Resolvers.DynamicContractlessObjectResolver";

		// Token: 0x040000E9 RID: 233
		private static readonly Lazy<DynamicAssembly> DynamicAssembly = new Lazy<DynamicAssembly>(() => new DynamicAssembly("MessagePack.Resolvers.DynamicContractlessObjectResolver"));

		// Token: 0x0200014E RID: 334
		private static class FormatterCache<T>
		{
			// Token: 0x060006A0 RID: 1696 RVA: 0x0001FA04 File Offset: 0x0001DC04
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
					object formatterDynamic = DynamicContractlessObjectResolver.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicContractlessObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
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
					if (typeInfo.IsAnonymous() || typeInfo.HasPrivateCtorForSerialization())
					{
						DynamicContractlessObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), true, true, false);
						return;
					}
					TypeInfo typeInfo2 = DynamicObjectTypeBuilder.BuildType(DynamicContractlessObjectResolver.DynamicAssembly.Value, typeof(T), true, true);
					if (typeInfo2 == null)
					{
						return;
					}
					DynamicContractlessObjectResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeInfo2.AsType());
					return;
				}
			}

			// Token: 0x0400028E RID: 654
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
