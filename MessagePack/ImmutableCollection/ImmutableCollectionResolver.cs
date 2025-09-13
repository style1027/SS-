using System;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000078 RID: 120
	public class ImmutableCollectionResolver : IFormatterResolver
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00016323 File Offset: 0x00014523
		private ImmutableCollectionResolver()
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001632B File Offset: 0x0001452B
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return ImmutableCollectionResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x0400019A RID: 410
		public static readonly ImmutableCollectionResolver Instance = new ImmutableCollectionResolver();

		// Token: 0x02000190 RID: 400
		private static class FormatterCache<T>
		{
			// Token: 0x04000377 RID: 887
			internal static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)ImmutableCollectionGetFormatterHelper.GetFormatter(typeof(T));
		}
	}
}
