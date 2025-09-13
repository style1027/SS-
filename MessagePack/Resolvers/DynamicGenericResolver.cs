using System;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	// Token: 0x02000035 RID: 53
	public sealed class DynamicGenericResolver : IFormatterResolver
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x0000A778 File Offset: 0x00008978
		private DynamicGenericResolver()
		{
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000A780 File Offset: 0x00008980
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicGenericResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000E1 RID: 225
		public static readonly DynamicGenericResolver Instance = new DynamicGenericResolver();

		// Token: 0x0200014A RID: 330
		private static class FormatterCache<T>
		{
			// Token: 0x0400028A RID: 650
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)DynamicGenericResolverGetFormatterHelper.GetFormatter(typeof(T));
		}
	}
}
