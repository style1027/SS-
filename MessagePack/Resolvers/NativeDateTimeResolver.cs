using System;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x0200003D RID: 61
	public sealed class NativeDateTimeResolver : IFormatterResolver
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x0000B830 File Offset: 0x00009A30
		private NativeDateTimeResolver()
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000B838 File Offset: 0x00009A38
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return NativeDateTimeResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000107 RID: 263
		public static readonly NativeDateTimeResolver Instance = new NativeDateTimeResolver();

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x04000108 RID: 264
		public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(NativeDateTimeResolver.Instance);

		// Token: 0x02000158 RID: 344
		private static class FormatterCache<T>
		{
			// Token: 0x040002A4 RID: 676
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)NativeDateTimeResolverGetFormatterHelper.GetFormatter(typeof(T));
		}
	}
}
