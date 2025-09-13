using System;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000030 RID: 48
	public sealed class BuiltinResolver : IFormatterResolver
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x0000A461 File Offset: 0x00008661
		private BuiltinResolver()
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000A469 File Offset: 0x00008669
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return BuiltinResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000D8 RID: 216
		public static readonly BuiltinResolver Instance = new BuiltinResolver();

		// Token: 0x02000145 RID: 325
		private static class FormatterCache<T>
		{
			// Token: 0x04000283 RID: 643
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)BuiltinResolverGetFormatterHelper.GetFormatter(typeof(T));
		}
	}
}
