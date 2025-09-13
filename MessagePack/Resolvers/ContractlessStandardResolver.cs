using System;
using System.Linq;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000042 RID: 66
	public sealed class ContractlessStandardResolver : IFormatterResolver
	{
		// Token: 0x06000201 RID: 513 RVA: 0x0000B95C File Offset: 0x00009B5C
		static ContractlessStandardResolver()
		{
			ContractlessStandardResolver.Instance = new ContractlessStandardResolver();
			ContractlessStandardResolver.Options = new MessagePackSerializerOptions(ContractlessStandardResolver.Instance);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000B9AC File Offset: 0x00009BAC
		private ContractlessStandardResolver()
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000B9B4 File Offset: 0x00009BB4
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return ContractlessStandardResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000110 RID: 272
		public static readonly ContractlessStandardResolver Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x04000111 RID: 273
		public static readonly MessagePackSerializerOptions Options;

		// Token: 0x04000112 RID: 274
		private static readonly IFormatterResolver[] Resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[]
		{
			DynamicObjectResolver.Instance,
			DynamicContractlessObjectResolver.Instance
		}).ToArray<IFormatterResolver>();

		// Token: 0x0200015D RID: 349
		private static class FormatterCache<T>
		{
			// Token: 0x060006C1 RID: 1729 RVA: 0x00020194 File Offset: 0x0001E394
			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					ContractlessStandardResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeFallbackFormatter.Instance;
					return;
				}
				IFormatterResolver[] resolvers = ContractlessStandardResolver.Resolvers;
				for (int i = 0; i < resolvers.Length; i++)
				{
					IMessagePackFormatter<T> formatter = resolvers[i].GetFormatter<T>();
					if (formatter != null)
					{
						ContractlessStandardResolver.FormatterCache<T>.Formatter = formatter;
						return;
					}
				}
			}

			// Token: 0x040002A9 RID: 681
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
