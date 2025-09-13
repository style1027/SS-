using System;
using System.Linq;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Default composited resolver, builtin -&gt; attribute -&gt; dynamic enum -&gt; dynamic generic -&gt; dynamic union -&gt; dynamic object -&gt; primitive.
	/// </summary>
	// Token: 0x02000041 RID: 65
	public sealed class StandardResolver : IFormatterResolver
	{
		// Token: 0x060001FE RID: 510 RVA: 0x0000B90F File Offset: 0x00009B0F
		static StandardResolver()
		{
			StandardResolver.Instance = new StandardResolver();
			StandardResolver.Options = new MessagePackSerializerOptions(StandardResolver.Instance);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B94C File Offset: 0x00009B4C
		private StandardResolver()
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B954 File Offset: 0x00009B54
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return StandardResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x0400010D RID: 269
		public static readonly StandardResolver Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x0400010E RID: 270
		public static readonly MessagePackSerializerOptions Options;

		// Token: 0x0400010F RID: 271
		private static readonly IFormatterResolver[] Resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[]
		{
			DynamicObjectResolver.Instance
		}).ToArray<IFormatterResolver>();

		// Token: 0x0200015C RID: 348
		private static class FormatterCache<T>
		{
			// Token: 0x060006C0 RID: 1728 RVA: 0x00020134 File Offset: 0x0001E334
			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					StandardResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)DynamicObjectTypeFallbackFormatter.Instance;
					return;
				}
				IFormatterResolver[] resolvers = StandardResolver.Resolvers;
				for (int i = 0; i < resolvers.Length; i++)
				{
					IMessagePackFormatter<T> formatter = resolvers[i].GetFormatter<T>();
					if (formatter != null)
					{
						StandardResolver.FormatterCache<T>.Formatter = formatter;
						return;
					}
				}
			}

			// Token: 0x040002A8 RID: 680
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
