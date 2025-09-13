using System;
using System.Linq;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000044 RID: 68
	public sealed class ContractlessStandardResolverAllowPrivate : IFormatterResolver
	{
		// Token: 0x06000207 RID: 519 RVA: 0x0000BA08 File Offset: 0x00009C08
		static ContractlessStandardResolverAllowPrivate()
		{
			ContractlessStandardResolverAllowPrivate.Instance = new ContractlessStandardResolverAllowPrivate();
			ContractlessStandardResolverAllowPrivate.Options = new MessagePackSerializerOptions(ContractlessStandardResolverAllowPrivate.Instance);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000BA58 File Offset: 0x00009C58
		private ContractlessStandardResolverAllowPrivate()
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000BA60 File Offset: 0x00009C60
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return ContractlessStandardResolverAllowPrivate.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000116 RID: 278
		public static readonly ContractlessStandardResolverAllowPrivate Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x04000117 RID: 279
		public static readonly MessagePackSerializerOptions Options;

		// Token: 0x04000118 RID: 280
		private static readonly IFormatterResolver[] Resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[]
		{
			DynamicObjectResolverAllowPrivate.Instance,
			DynamicContractlessObjectResolverAllowPrivate.Instance
		}).ToArray<IFormatterResolver>();

		// Token: 0x0200015F RID: 351
		private static class FormatterCache<T>
		{
			// Token: 0x060006C3 RID: 1731 RVA: 0x00020254 File Offset: 0x0001E454
			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					ContractlessStandardResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeFallbackFormatter.Instance;
					return;
				}
				IFormatterResolver[] resolvers = ContractlessStandardResolverAllowPrivate.Resolvers;
				for (int i = 0; i < resolvers.Length; i++)
				{
					IMessagePackFormatter<T> formatter = resolvers[i].GetFormatter<T>();
					if (formatter != null)
					{
						ContractlessStandardResolverAllowPrivate.FormatterCache<T>.Formatter = formatter;
						return;
					}
				}
			}

			// Token: 0x040002AB RID: 683
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
