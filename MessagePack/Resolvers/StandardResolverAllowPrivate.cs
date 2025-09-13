using System;
using System.Linq;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000043 RID: 67
	public sealed class StandardResolverAllowPrivate : IFormatterResolver
	{
		// Token: 0x06000204 RID: 516 RVA: 0x0000B9BB File Offset: 0x00009BBB
		static StandardResolverAllowPrivate()
		{
			StandardResolverAllowPrivate.Instance = new StandardResolverAllowPrivate();
			StandardResolverAllowPrivate.Options = new MessagePackSerializerOptions(StandardResolverAllowPrivate.Instance);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		private StandardResolverAllowPrivate()
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000BA00 File Offset: 0x00009C00
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return StandardResolverAllowPrivate.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000113 RID: 275
		public static readonly StandardResolverAllowPrivate Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x04000114 RID: 276
		public static readonly MessagePackSerializerOptions Options;

		// Token: 0x04000115 RID: 277
		private static readonly IFormatterResolver[] Resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[]
		{
			DynamicObjectResolverAllowPrivate.Instance
		}).ToArray<IFormatterResolver>();

		// Token: 0x0200015E RID: 350
		private static class FormatterCache<T>
		{
			// Token: 0x060006C2 RID: 1730 RVA: 0x000201F4 File Offset: 0x0001E3F4
			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					StandardResolverAllowPrivate.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeFallbackFormatter.Instance;
					return;
				}
				IFormatterResolver[] resolvers = StandardResolverAllowPrivate.Resolvers;
				for (int i = 0; i < resolvers.Length; i++)
				{
					IMessagePackFormatter<T> formatter = resolvers[i].GetFormatter<T>();
					if (formatter != null)
					{
						StandardResolverAllowPrivate.FormatterCache<T>.Formatter = formatter;
						return;
					}
				}
			}

			// Token: 0x040002AA RID: 682
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
