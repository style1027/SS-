using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	// Token: 0x02000040 RID: 64
	public sealed class PrimitiveObjectResolver : IFormatterResolver
	{
		// Token: 0x060001FC RID: 508 RVA: 0x0000B900 File Offset: 0x00009B00
		private PrimitiveObjectResolver()
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B908 File Offset: 0x00009B08
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return PrimitiveObjectResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x0400010B RID: 267
		public static readonly PrimitiveObjectResolver Instance = new PrimitiveObjectResolver();

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x0400010C RID: 268
		public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(PrimitiveObjectResolver.Instance);

		// Token: 0x0200015B RID: 347
		private static class FormatterCache<T>
		{
			// Token: 0x040002A7 RID: 679
			public static readonly IMessagePackFormatter<T> Formatter = (typeof(T) == typeof(object)) ? ((IMessagePackFormatter<T>)PrimitiveObjectFormatter.Instance) : null;
		}
	}
}
